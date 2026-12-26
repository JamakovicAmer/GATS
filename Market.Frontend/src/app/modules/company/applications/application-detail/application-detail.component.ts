import { Component, computed, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { GetApplicationByIdQueryDto, SalaryFit } from '../../../../api-services/applications/applications-api.model';
import { ApplicationsApiService } from '../../../../api-services/applications/applications-api.service';
import { CompanyRole } from '../../../../api-services/companies/companies-api.model';
import { PipelineStageType } from '../../../../api-services/pipeline-stages/pipeline-stages-api.model';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { AuthFacadeService } from '../../../../core/services/auth/auth-facade.service';
import { ToasterService } from '../../../../core/services/toaster.service';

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
