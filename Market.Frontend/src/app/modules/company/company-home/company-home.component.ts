import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { CompanyRole, GetCompanyDashboardQueryDto } from '../../../api-services/companies/companies-api.model';
import { CompaniesApiService } from '../../../api-services/companies/companies-api.service';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { CurrentUserService } from '../../../core/services/auth/current-user.service';

/** One bar of "applications per stage" */
interface StageBar {
  labelKey: string;
  count: number;
  /** bar width in % of the largest count */
  width: number;
}

/**
 * Start page of the company area (/company): welcome text for the role and the dashboard
 * (open posts, new applications, average time to hire, license, applications per stage).
 */
@Component({
  selector: 'app-company-home',
  standalone: false,
  templateUrl: './company-home.component.html',
  styleUrl: './company-home.component.scss'
})
export class CompanyHomeComponent implements OnInit {
  private companiesApi = inject(CompaniesApiService);
  private destroyRef = inject(DestroyRef);

  protected currentUser = inject(CurrentUserService);
  protected readonly CompanyRole = CompanyRole;

  dashboard: GetCompanyDashboardQueryDto | null = null;
  bars: StageBar[] = [];
  isLoading = true;
  errorMessage: string | null = null;

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.isLoading = true;
    this.errorMessage = null;
    this.companiesApi
      .getDashboard()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (dashboard) => {
          this.dashboard = dashboard;
          this.bars = this.toBars(dashboard);
          this.isLoading = false;
        },
        error: (err) => {
          this.errorMessage = getErrorMessage(err);
          this.isLoading = false;
        }
      });
  }

  get hasApplications(): boolean {
    return this.bars.some((b) => b.count > 0);
  }

  /** Fixed order of the pipeline: applied, custom stages, hired, rejected */
  private toBars(d: GetCompanyDashboardQueryDto): StageBar[] {
    const rows = [
      { labelKey: 'PIPELINE.SYSTEM.2', count: d.appliedCount },
      { labelKey: 'COMPANY.DASHBOARD.CUSTOM_STAGES', count: d.customStagesCount },
      { labelKey: 'PIPELINE.SYSTEM.3', count: d.hiredCount },
      { labelKey: 'PIPELINE.SYSTEM.4', count: d.rejectedCount }
    ];
    const max = Math.max(...rows.map((r) => r.count), 1);
    return rows.map((r) => ({ ...r, width: (r.count / max) * 100 }));
  }
}
