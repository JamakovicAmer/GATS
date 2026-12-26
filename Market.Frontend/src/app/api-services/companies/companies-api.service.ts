import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { LoginCommandDto } from '../auth/auth-api.model';
import {
  GetCompanyDashboardQueryDto,
  GetCompanySettingsQueryDto,
  GetCurrentCompanyQueryDto,
  GetMyCompaniesQueryDto,
  RegisterCompanyCommand,
  RegisterCompanyCommandDto,
  SwitchCompanyCommand,
  UpdateCompanySettingsCommand,
  UpdateCurrentCompanyCommand
} from './companies-api.model';

/**
 * Companies (tenants). Calls that change tokens (register, switch) are used through AuthFacadeService,
 * which also stores the new tokens.
 */
@Injectable({
  providedIn: 'root'
})
export class CompaniesApiService {
  private readonly baseUrl = `${environment.apiUrl}/Companies`;
  private http = inject(HttpClient);

  /**
   * POST /Companies/register (anonymous) → 201 + owner tokens
   */
  register(payload: RegisterCompanyCommand): Observable<RegisterCompanyCommandDto> {
    return this.http.post<RegisterCompanyCommandDto>(`${this.baseUrl}/register`, payload);
  }

  /**
   * GET /Companies/my – companies of the current user (company switcher)
   */
  getMy(): Observable<GetMyCompaniesQueryDto[]> {
    return this.http.get<GetMyCompaniesQueryDto[]>(`${this.baseUrl}/my`);
  }

  /**
   * POST /Companies/switch → new tokens for another company of the user
   */
  switch(payload: SwitchCompanyCommand): Observable<LoginCommandDto> {
    return this.http.post<LoginCommandDto>(`${this.baseUrl}/switch`, payload);
  }

  /**
   * GET /Companies/current – the active company (any member)
   */
  getCurrent(): Observable<GetCurrentCompanyQueryDto> {
    return this.http.get<GetCurrentCompanyQueryDto>(`${this.baseUrl}/current`);
  }

  /**
   * PUT /Companies/current – Owner only (others get 403)
   */
  updateCurrent(payload: UpdateCurrentCompanyCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/current`, payload);
  }

  /**
   * GET /Companies/dashboard – key numbers of the active company (any member)
   */
  getDashboard(): Observable<GetCompanyDashboardQueryDto> {
    return this.http.get<GetCompanyDashboardQueryDto>(`${this.baseUrl}/dashboard`);
  }

  /**
   * GET /Companies/settings – default currency and candidate email templates (any member)
   */
  getSettings(): Observable<GetCompanySettingsQueryDto> {
    return this.http.get<GetCompanySettingsQueryDto>(`${this.baseUrl}/settings`);
  }

  /**
   * PUT /Companies/settings – Owner only (others get 403)
   */
  updateSettings(payload: UpdateCompanySettingsCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/settings`, payload);
  }
}
