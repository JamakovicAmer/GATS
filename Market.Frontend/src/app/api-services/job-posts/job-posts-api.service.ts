import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  GetJobPostByIdQueryDto,
  GetPublishingStatusQueryDto,
  ListJobPostsRequest,
  ListJobPostsResponse,
  UpsertJobPostCommand
} from './job-posts-api.model';

/**
 * Job posts of the active company. Reading: every member; create, update, delete: Owner or Recruiter.
 */
@Injectable({
  providedIn: 'root'
})
export class JobPostsApiService {
  private readonly baseUrl = `${environment.apiUrl}/JobPosts`;
  private http = inject(HttpClient);

  /** GET /JobPosts?search=&status=&cityId=&jobCategoryId=&paging.page=&paging.pageSize= */
  list(request?: ListJobPostsRequest): Observable<ListJobPostsResponse> {
    const params = request ? buildHttpParams(request) : undefined;
    return this.http.get<ListJobPostsResponse>(this.baseUrl, { params });
  }

  /** GET /JobPosts/publishing-status: license and how many posts are published of the plan limit */
  getPublishingStatus(): Observable<GetPublishingStatusQueryDto> {
    return this.http.get<GetPublishingStatusQueryDto>(`${this.baseUrl}/publishing-status`);
  }

  /** GET /JobPosts/{id} */
  getById(id: number): Observable<GetJobPostByIdQueryDto> {
    return this.http.get<GetJobPostByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  /** POST /JobPosts → 201 { id } (new draft) */
  create(payload: UpsertJobPostCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, payload);
  }

  /** PUT /JobPosts/{id} → 204; closed or archived post → 409 */
  update(id: number, payload: UpsertJobPostCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  /** POST /JobPosts/{id}/publish → 204 (Draft → Published); deadline passed → 409 */
  publish(id: number): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${id}/publish`, null);
  }

  /** POST /JobPosts/{id}/close → 204 (Published → Closed) */
  close(id: number): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${id}/close`, null);
  }

  /** POST /JobPosts/{id}/archive → 204 (Closed → Archived) */
  archive(id: number): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${id}/archive`, null);
  }

  /** DELETE /JobPosts/{id} → 204 (drafts only, soft delete) */
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
