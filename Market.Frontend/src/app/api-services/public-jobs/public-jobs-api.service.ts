import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import {
  GetPublicJobPostQueryDto,
  SearchPublicJobPostsRequest,
  SearchPublicJobPostsResponse
} from './public-jobs-api.model';

/**
 * Public job pages for candidates (no login).
 */
@Injectable({
  providedIn: 'root'
})
export class PublicJobsApiService {
  private readonly baseUrl = `${environment.apiUrl}/public/jobs`;
  private http = inject(HttpClient);

  /** GET /public/jobs?search=&cityId=&employmentTypeId=&company=&minSalary=&paging.page=&paging.pageSize= */
  search(request: SearchPublicJobPostsRequest): Observable<SearchPublicJobPostsResponse> {
    return this.http.get<SearchPublicJobPostsResponse>(this.baseUrl, { params: buildHttpParams(request) });
  }

  /** GET /public/jobs/{token}; unknown or no longer open → 404 */
  getByToken(token: string): Observable<GetPublicJobPostQueryDto> {
    return this.http.get<GetPublicJobPostQueryDto>(`${this.baseUrl}/${token}`);
  }
}
