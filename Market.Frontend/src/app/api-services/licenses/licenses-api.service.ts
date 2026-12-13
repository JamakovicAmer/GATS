import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import {
  ActivateFreeLicenseCommandDto,
  CancelLicenseCommandDto,
  GetCurrentLicenseQueryDto,
  GetRefundPreviewQueryDto,
  ListPaymentTransactionsRequest,
  ListPaymentTransactionsResponse,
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

  /** GET /Licenses/current/refund-preview → what would be refunded if cancelled now */
  getRefundPreview(): Observable<GetRefundPreviewQueryDto> {
    return this.http.get<GetRefundPreviewQueryDto>(`${this.baseUrl}/current/refund-preview`);
  }

  /** GET /Licenses/payments?search=&type=&currency=&fromUtc=&toUtc=&paging.page=&paging.pageSize= */
  listPayments(request?: ListPaymentTransactionsRequest): Observable<ListPaymentTransactionsResponse> {
    const params = request ? buildHttpParams(request) : undefined;
    return this.http.get<ListPaymentTransactionsResponse>(`${this.baseUrl}/payments`, { params });
  }

  /** POST /Licenses/current/cancel → cancels the current license and refunds unused days */
  cancelCurrent(): Observable<CancelLicenseCommandDto> {
    return this.http.post<CancelLicenseCommandDto>(`${this.baseUrl}/current/cancel`, null);
  }
}
