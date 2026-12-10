import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ListLicenseOffersQueryDto } from './licenses-api.model';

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
}
