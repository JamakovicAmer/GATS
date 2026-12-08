import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  GetLicensePlanByIdQueryDto,
  ListLicensePlansRequest,
  ListLicensePlansResponse,
  UpsertLicensePlanCommand
} from './license-plans-api.model';

/**
 * License plans – administration (platform administrator only).
 */
@Injectable({
  providedIn: 'root'
})
export class LicensePlansApiService {
  private readonly baseUrl = `${environment.apiUrl}/LicensePlans`;
  private http = inject(HttpClient);

  /** GET /LicensePlans?search=&isActive=&isFree=&paging.page=&paging.pageSize= */
  list(request?: ListLicensePlansRequest): Observable<ListLicensePlansResponse> {
    const params = request ? buildHttpParams(request) : undefined;
    return this.http.get<ListLicensePlansResponse>(this.baseUrl, { params });
  }

  /** GET /LicensePlans/{id} */
  getById(id: number): Observable<GetLicensePlanByIdQueryDto> {
    return this.http.get<GetLicensePlanByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  /** POST /LicensePlans → 201 { id } */
  create(payload: UpsertLicensePlanCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, payload);
  }

  /** PUT /LicensePlans/{id} → 204 */
  update(id: number, payload: UpsertLicensePlanCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  /** DELETE /LicensePlans/{id} → 204 (soft delete) */
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
