import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { CompaniesApiService } from '../../../api-services/companies/companies-api.service';
import { CompanyRole, GetMyCompaniesQueryDto } from '../../../api-services/companies/companies-api.model';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { AuthFacadeService } from '../../../core/services/auth/auth-facade.service';
import { ToasterService } from '../../../core/services/toaster.service';

/**
 * Layout of the company area: sidebar with the active company, the user's role, the company switcher
 * (only when the user is a member of more than one company) and the menu.
 * Styles: the same shell as the admin panel (admin-layout.component.scss) + company-layout.component.scss.
 */
@Component({
  selector: 'app-company-layout',
  standalone: false,
  templateUrl: './company-layout.component.html',
  styleUrls: ['../../admin/admin-layout/admin-layout.component.scss', './company-layout.component.scss']
})
export class CompanyLayoutComponent implements OnInit {
  private companiesApi = inject(CompaniesApiService);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);
  auth = inject(AuthFacadeService);

  protected readonly CompanyRole = CompanyRole;

  companies: GetMyCompaniesQueryDto[] = [];
  isSwitching = false;

  currentLang: string;
  languages = [
    { code: 'bs', name: 'Bosanski', flag: '🇧🇦' },
    { code: 'en', name: 'English', flag: '🇬🇧' }
  ];

  constructor() {
    this.currentLang = this.translate.currentLang || 'bs';
  }

  get activeCompany(): GetMyCompaniesQueryDto | undefined {
    return this.companies.find(c => c.isActive);
  }

  ngOnInit(): void {
    this.loadCompanies();
  }

  switchCompany(company: GetMyCompaniesQueryDto): void {
    if (company.isActive || this.isSwitching) {
      return;
    }

    this.isSwitching = true;
    this.auth.switchCompany(company.companyId).subscribe({
      next: () => {
        this.isSwitching = false;
        this.toaster.success(this.translate.instant('COMPANY.SWITCHED', { name: company.name }));
        this.loadCompanies();
        // pages of the previous company must not stay on the screen
        this.router.navigate(['/company']);
      },
      error: (err) => {
        this.isSwitching = false;
        this.toaster.error(getErrorMessage(err));
      }
    });
  }

  switchLanguage(langCode: string): void {
    this.currentLang = langCode;
    this.translate.use(langCode);
    localStorage.setItem('language', langCode);
  }

  getCurrentLanguage() {
    return this.languages.find(lang => lang.code === this.currentLang);
  }

  private loadCompanies(): void {
    this.companiesApi
      .getMy()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (companies) => (this.companies = companies),
        // the menu still works without the company name
        error: () => (this.companies = [])
      });
  }
}
