import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { GetLookupsQueryDto } from './lookups-api.model';

/**
 * Lookup lists (cities, industries, job categories, employment types, seniority levels, work modes).
 */
@Injectable({
  providedIn: 'root'
})
export class LookupsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Lookups`;
  private http = inject(HttpClient);

  /**
   * GET /Lookups (anonymous) – all lookup lists in one response
   */
  getAll(): Observable<GetLookupsQueryDto> {
    return this.http.get<GetLookupsQueryDto>(this.baseUrl);
  }
}
