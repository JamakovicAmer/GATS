import { CdkDrag, CdkDragDrop, CdkDropList, transferArrayItem } from '@angular/cdk/drag-drop';
import { Component, computed, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import {
  BoardCardDto,
  BoardColumnDto,
  GetJobBoardQueryDto
} from '../../../../api-services/applications/applications-api.model';
import { ApplicationsApiService } from '../../../../api-services/applications/applications-api.service';
import { CompanyRole } from '../../../../api-services/companies/companies-api.model';
import { JobPostStatus } from '../../../../api-services/job-posts/job-posts-api.model';
import { PipelineStageType } from '../../../../api-services/pipeline-stages/pipeline-stages-api.model';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { currencyLabel } from '../../../../core/locale/currency-label';
import { AuthFacadeService } from '../../../../core/services/auth/auth-facade.service';
import { ToasterService } from '../../../../core/services/toaster.service';

/**
 * Kanban board of a job post (/company/jobs/:id/board): one column per pipeline stage, one card per application.
 * Owner and Recruiter drag cards between Applied and the custom stages. Hired and Rejected are decisions with
 * their own confirmed action, so they do not accept dropped cards.
 */
@Component({
  selector: 'app-job-board',
  standalone: false,
  templateUrl: './job-board.component.html',
  styleUrl: './job-board.component.scss'
})
export class JobBoardComponent implements OnInit {
  private api = inject(ApplicationsApiService);
  private auth = inject(AuthFacadeService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private route = inject(ActivatedRoute);
  private destroyRef = inject(DestroyRef);

  readonly currencyLabel = currencyLabel;

  private readonly canManageRole = computed(() => {
    const role = this.auth.companyRole();
    return role === CompanyRole.Owner || role === CompanyRole.Recruiter;
  });

  jobPostId = 0;
  board: GetJobBoardQueryDto | null = null;
  isLoading = true;
  errorMessage: string | null = null;

  /** Cards can be moved by Owner and Recruiter, unless the post is archived */
  get canMove(): boolean {
    return this.canManageRole() && this.board?.jobStatus !== JobPostStatus.Archived;
  }

  ngOnInit(): void {
    this.jobPostId = Number(this.route.snapshot.paramMap.get('id'));
    this.load();
  }

  load(): void {
    this.isLoading = true;
    this.api
      .getBoard(this.jobPostId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (board) => {
          this.board = board;
          this.errorMessage = null;
          this.isLoading = false;
        },
        error: (err) => {
          this.errorMessage = getErrorMessage(err);
          this.isLoading = false;
        }
      });
  }

  columnName(column: BoardColumnDto): string {
    return column.stageType === PipelineStageType.Custom
      ? column.name
      : this.translate.instant('PIPELINE.SYSTEM.' + column.stageType);
  }

  /** Hired and Rejected never accept a dropped card */
  isDropTarget(column: BoardColumnDto): boolean {
    return column.stageType !== PipelineStageType.Hired && column.stageType !== PipelineStageType.Rejected;
  }

  readonly enterPredicate = (_drag: CdkDrag<BoardCardDto>, drop: CdkDropList<BoardColumnDto>): boolean =>
    this.isDropTarget(drop.data);

  /**
   * The card moves on the screen right away; if the server refuses, the board is loaded again
   * so it shows the real state.
   */
  onDrop(event: CdkDragDrop<BoardColumnDto>): void {
    const from = event.previousContainer.data;
    const to = event.container.data;

    if (from === to) {
      // the order inside a column is by application date, so moving inside a column changes nothing
      return;
    }

    const card = from.cards[event.previousIndex];
    transferArrayItem(from.cards, to.cards, event.previousIndex, event.currentIndex);

    this.api
      .moveToStage(card.applicationId, to.stageId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.toaster.success(this.translate.instant('BOARD.MOVED', { name: card.applicantName })),
        error: (err) => {
          this.toaster.error(getErrorMessage(err));
          this.load();
        }
      });
  }
}
