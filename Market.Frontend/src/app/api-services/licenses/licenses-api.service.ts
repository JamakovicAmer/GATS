import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ActivateFreeLicenseCommandDto,
  GetCurrentLicenseQueryDto,
  ListLicenseOffersQueryDto,
  PurchaseLicenseCommand,
  PurchaseLicenseCommandDto
} from './licenses-api.model';

/**
 * Licenses of the active company: offers, purchase, cancellation, payments (company owner only).
 */
@Injectable({
  providedIn: 'root'
})
export class LicensesApiService {
  private readonly baseUrl = `${environment.apiUrl}/Licenses`;
  private http = inject(HttpClient);

  /** GET /Licenses/offers?currency= → active plans with prices in the chosen currency */
  getOffers(currency: string): Observable<ListLicenseOffersQueryDto> {
    const params = new HttpParams().set('currency', currency);
    return this.http.get<ListLicenseOffersQueryDto>(`${this.baseUrl}/offers`, { params });
  }

  /** GET /Licenses/current → valid license of the active company (license = null when none) */
  getCurrent(): Observable<GetCurrentLicenseQueryDto> {
    return this.http.get<GetCurrentLicenseQueryDto>(`${this.baseUrl}/current`);
  }

  /** POST /Licenses/purchase → 201 (simulated payment) */
  purchase(payload: PurchaseLicenseCommand): Observable<PurchaseLicenseCommandDto> {
    return this.http.post<PurchaseLicenseCommandDto>(`${this.baseUrl}/purchase`, payload);
  }

  /** POST /Licenses/activate-free → 201 (trial, once per company, no payment) */
  activateFree(): Observable<ActivateFreeLicenseCommandDto> {
    return this.http.post<ActivateFreeLicenseCommandDto>(`${this.baseUrl}/activate-free`, null);
  }
}
