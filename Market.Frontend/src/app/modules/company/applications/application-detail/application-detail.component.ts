import { Component, computed, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { filter, Observable, switchMap } from 'rxjs';
import { DecideApplicationCommandDto, GetApplicationByIdQueryDto, SalaryFit } from '../../../../api-services/applications/applications-api.model';
import { ApplicationsApiService } from '../../../../api-services/applications/applications-api.service';
import { CompanyRole } from '../../../../api-services/companies/companies-api.model';
import { PipelineStageType } from '../../../../api-services/pipeline-stages/pipeline-stages-api.model';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { AuthFacadeService } from '../../../../core/services/auth/auth-facade.service';
import { ToasterService } from '../../../../core/services/toaster.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';

/**
 * Application details (/company/applications/:id): applicant data, the application itself and the CV download.
 * Every member of the company opens it from the board.
 */
@Component({
  selector: 'app-application-detail',
  standalone: false,
  templateUrl: './application-detail.component.html',
  styleUrl: './application-detail.component.scss'
})
export class ApplicationDetailComponent implements OnInit {
  private api = inject(ApplicationsApiService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private route = inject(ActivatedRoute);
  private destroyRef = inject(DestroyRef);
  private auth = inject(AuthFacadeService);
  private dialog = inject(DialogHelperService);

  /** Owner and Recruiter write notes and ratings; a Viewer only reads */
  readonly canManage = computed(() => {
    const role = this.auth.companyRole();
    return role === CompanyRole.Owner || role === CompanyRole.Recruiter;
  });

  readonly SalaryFit = SalaryFit;
  readonly salaryFitKey: Record<SalaryFit, string> = {
    [SalaryFit.NoJobSalary]: 'APPLICATION.SALARY_NO_JOB_SALARY',
    [SalaryFit.InRange]: 'APPLICATION.SALARY_IN_RANGE',
    [SalaryFit.Above]: 'APPLICATION.SALARY_ABOVE',
    [SalaryFit.Below]: 'APPLICATION.SALARY_BELOW'
  };

  applicationId = 0;
  application: GetApplicationByIdQueryDto | null = null;
  isLoading = true;
  isDownloading = false;
  isDeciding = false;
  /** Changes after a decision, so the stage history loads again */
  historyVersion = 0;
  errorMessage: string | null = null;

  ngOnInit(): void {
    this.applicationId = Number(this.route.snapshot.paramMap.get('id'));
    this.load();
  }

  load(): void {
    this.isLoading = true;
    this.api
      .getById(this.applicationId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (application) => {
          this.application = application;
          this.errorMessage = null;
          this.isLoading = false;
        },
        error: (err) => {
          this.errorMessage = getErrorMessage(err);
          this.isLoading = false;
        }
      });
  }

  stageName(app: GetApplicationByIdQueryDto): string {
    if (app.currentStageType === null) {
      return '';
    }
    return app.currentStageType === PipelineStageType.Custom
      ? (app.currentStageName ?? '')
      : this.translate.instant('PIPELINE.SYSTEM.' + app.currentStageType);
  }

  /** Hire and reject are offered while the application is not in a final stage */
  canDecide(app: GetApplicationByIdQueryDto): boolean {
    return (
      this.canManage() &&
      app.jobPostId !== null &&
      app.currentStageType !== PipelineStageType.Hired &&
      app.currentStageType !== PipelineStageType.Rejected
    );
  }

  hire(): void {
    this.decide('APPLICATION.HIRE_TITLE', 'APPLICATION.HIRE_CONFIRM', 'APPLICATION.HIRED', (id) => this.api.hire(id));
  }

  /** The hire that fills the last open position closes the post; the toast says so */
  private onDecided(result: DecideApplicationCommandDto | null): void {
    if (result?.jobPostClosed) {
      this.toaster.info(this.translate.instant('APPLICATION.JOB_CLOSED'));
    }
  }

  reject(): void {
    this.decide('APPLICATION.REJECT_TITLE', 'APPLICATION.REJECT_CONFIRM', 'APPLICATION.REJECTED', (id) => this.api.reject(id));
  }

  /** Confirmation modal, then the call; the page loads again to show the new stage and history */
  private decide(titleKey: string, messageKey: string, doneKey: string, call: (id: number) => Observable<DecideApplicationCommandDto | void>): void {
    const app = this.application;
    if (!app || this.isDeciding) {
      return;
    }

    this.dialog
      .confirm(titleKey, messageKey, { name: `${app.firstName} ${app.lastName}` })
      .pipe(
        filter((result) => result?.button === DialogButton.YES),
        switchMap(() => {
          this.isDeciding = true;
          return call(app.id);
        }),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe({
        next: (result) => {
          this.isDeciding = false;
          this.toaster.success(this.translate.instant(doneKey));
          this.onDecided(result || null);
          this.historyVersion++;
          this.load();
        },
        error: (err) => {
          this.isDeciding = false;
          this.toaster.error(getErrorMessage(err));
        }
      });
  }

  /** Saves the PDF under its original name (temporary object URL, removed right after the click). */
  downloadCv(): void {
    const app = this.application;
    if (!app || this.isDownloading) {
      return;
    }

    this.isDownloading = true;
    this.api
      .downloadCv(app.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (blob) => {
          const url = URL.createObjectURL(blob);
          const link = document.createElement('a');
          link.href = url;
          link.download = app.cvFileName;
          link.click();
          URL.revokeObjectURL(url);
          this.isDownloading = false;
        },
        error: () => {
          this.toaster.error(this.translate.instant('APPLICATION.CV_ERROR'));
          this.isDownloading = false;
        }
      });
  }
}
