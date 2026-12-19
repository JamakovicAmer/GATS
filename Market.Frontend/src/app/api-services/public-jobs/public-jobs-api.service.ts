import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import {
  GetPublicJobPostQueryDto,
  SearchPublicJobPostsRequest,
  SearchPublicJobPostsResponse,
  SubmitApplicationRequest,
  SubmitApplicationResult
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

  /**
   * POST /public/jobs/{token}/apply as multipart/form-data (fields + CV).
   * 201 → result; 400 field errors; 404 post not open; 409 already applied with this email.
   */
  apply(token: string, request: SubmitApplicationRequest, cv: File): Observable<SubmitApplicationResult> {
    const body = new FormData();
    for (const [key, value] of Object.entries(request)) {
      if (value !== null && value !== undefined) {
        // the server binds the names case-insensitively (firstName → FirstName)
        body.append(key, String(value));
      }
    }
    body.append('cv', cv, cv.name);
    return this.http.post<SubmitApplicationResult>(`${this.baseUrl}/${token}/apply`, body);
  }
}
