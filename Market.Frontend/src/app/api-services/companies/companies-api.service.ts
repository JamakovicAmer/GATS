import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { RegisterCompanyCommand, RegisterCompanyCommandDto } from './companies-api.model';

/**
 * Companies (tenants). To register a company use AuthFacadeService.registerCompany(),
 * which also logs the owner in.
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
}
