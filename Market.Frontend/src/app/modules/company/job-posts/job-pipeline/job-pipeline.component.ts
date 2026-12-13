import { Component, computed, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { filter, forkJoin, Observable, switchMap, tap } from 'rxjs';
import { CompanyRole } from '../../../../api-services/companies/companies-api.model';
import { GetJobPostByIdQueryDto, JobPostStatus } from '../../../../api-services/job-posts/job-posts-api.model';
import { JobPostsApiService } from '../../../../api-services/job-posts/job-posts-api.service';
import {
  ListPipelineStagesQueryDto,
  PipelineStageType
} from '../../../../api-services/pipeline-stages/pipeline-stages-api.model';
import { PipelineStagesApiService } from '../../../../api-services/pipeline-stages/pipeline-stages-api.service';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { AuthFacadeService } from '../../../../core/services/auth/auth-facade.service';
import { ToasterService } from '../../../../core/services/toaster.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';

/** Same limits as PipelineStageEntity.Constraints on the backend. */
export const PIPELINE_STAGE_CONSTRAINTS = {
  nameMaxLength: 100,
  maxCustomStages: 10
} as const;

/**
 * Pipeline stages of a job post (/company/jobs/:id/stages). Every member sees the stages in board order;
 * Owner and Recruiter add, rename, move and delete custom stages. Applied, Hired and Rejected are fixed.
 */
@Component({
  selector: 'app-job-pipeline',
  standalone: false,
  templateUrl: './job-pipeline.component.html',
  styleUrl: './job-pipeline.component.scss'
})
export class JobPipelineComponent implements OnInit {
  private stagesApi = inject(PipelineStagesApiService);
  private jobPostsApi = inject(JobPostsApiService);
  private auth = inject(AuthFacadeService);
  private dialogHelper = inject(DialogHelperService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private destroyRef = inject(DestroyRef);

  protected readonly limits = PIPELINE_STAGE_CONSTRAINTS;
  protected readonly PipelineStageType = PipelineStageType;

  /** Owner and Recruiter (a Viewer only reads) */
  readonly canManageRole = computed(() => {
    const role = this.auth.companyRole();
    return role === CompanyRole.Owner || role === CompanyRole.Recruiter;
  });

  jobPostId = 0;
  post: GetJobPostByIdQueryDto | null = null;
  stages: ListPipelineStagesQueryDto[] = [];
  isLoading = false;
  errorMessage: string | null = null;

  /** stage that is being renamed (null = none) */
  editingId: number | null = null;

  readonly newNameControl = new FormControl('', {
    nonNullable: true,
    validators: [Validators.required, Validators.maxLength(PIPELINE_STAGE_CONSTRAINTS.nameMaxLength)]
  });
  readonly editNameControl = new FormControl('', {
    nonNullable: true,
    validators: [Validators.required, Validators.maxLength(PIPELINE_STAGE_CONSTRAINTS.nameMaxLength)]
  });

  /** Owner or Recruiter, and the post is not closed or archived (the backend checks both again) */
  get canEdit(): boolean {
    const status = this.post?.status;
    return this.canManageRole() && (status === JobPostStatus.Draft || status === JobPostStatus.Published);
  }

  get customStages(): ListPipelineStagesQueryDto[] {
    return this.stages.filter((s) => !s.isSystem);
  }

  get limitReached(): boolean {
    return this.customStages.length >= this.limits.maxCustomStages;
  }

  ngOnInit(): void {
    this.jobPostId = Number(this.route.snapshot.paramMap.get('id'));
    this.isLoading = true;

    forkJoin({ post: this.jobPostsApi.getById(this.jobPostId), stages: this.stagesApi.list(this.jobPostId) })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: ({ post, stages }) => {
          this.post = post;
          this.stages = stages;
          this.isLoading = false;
        },
        error: (err) => {
          this.isLoading = false;
          this.toaster.error(getErrorMessage(err));
          this.router.navigate(['/company/jobs']);
        }
      });
  }

  /** System stages are shown translated, custom ones as the company named them */
  stageName(stage: ListPipelineStagesQueryDto): string {
    return stage.isSystem ? this.translate.instant('PIPELINE.SYSTEM.' + stage.stageType) : stage.name;
  }

  add(): void {
    this.newNameControl.markAsTouched();
    const name = this.newNameControl.value.trim();
    if (this.newNameControl.invalid || !name || this.isLoading) {
      return;
    }

    this.run(this.stagesApi.add(this.jobPostId, { name }), 'PIPELINE.ADDED', () => this.newNameControl.reset());
  }

  startRename(stage: ListPipelineStagesQueryDto): void {
    this.editingId = stage.id;
    this.editNameControl.setValue(stage.name);
  }

  cancelRename(): void {
    this.editingId = null;
  }

  saveRename(stage: ListPipelineStagesQueryDto): void {
    this.editNameControl.markAsTouched();
    const name = this.editNameControl.value.trim();
    if (this.editNameControl.invalid || !name || this.isLoading) {
      return;
    }
    if (name === stage.name) {
      this.editingId = null;
      return;
    }

    this.run(this.stagesApi.rename(this.jobPostId, stage.id, { name }), 'PIPELINE.RENAMED', () => (this.editingId = null));
  }

  /** Moves a custom stage one place up (-1) or down (+1) among the custom stages */
  move(stage: ListPipelineStagesQueryDto, direction: -1 | 1): void {
    const ids = this.customStages.map((s) => s.id);
    const index = ids.indexOf(stage.id);
    const target = index + direction;
    if (index < 0 || target < 0 || target >= ids.length || this.isLoading) {
      return;
    }

    [ids[index], ids[target]] = [ids[target], ids[index]];
    this.run(this.stagesApi.reorder(this.jobPostId, { stageIds: ids }), null);
  }

  remove(stage: ListPipelineStagesQueryDto): void {
    this.dialogHelper
      .confirmDelete(stage.name, 'PIPELINE.DELETE_CONFIRM')
      .pipe(filter((result) => result?.button === DialogButton.DELETE))
      .subscribe(() => this.run(this.stagesApi.delete(this.jobPostId, stage.id), 'PIPELINE.DELETED'));
  }

  /** Sends a change, then reloads the stages (the server decides the final order) */
  private run(request$: Observable<unknown>, successKey: string | null, onSuccess?: () => void): void {
    this.isLoading = true;
    request$
      .pipe(
        tap(() => onSuccess?.()),
        switchMap(() => this.stagesApi.list(this.jobPostId)),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe({
        next: (stages) => {
          this.stages = stages;
          this.isLoading = false;
          if (successKey) {
            this.toaster.success(this.translate.instant(successKey));
          }
        },
        error: (err) => {
          this.isLoading = false;
          this.toaster.error(getErrorMessage(err));
          // e.g. someone else changed the stages in the meantime: show the current state
          this.stagesApi.list(this.jobPostId).subscribe((stages) => (this.stages = stages));
        }
      });
  }
}
