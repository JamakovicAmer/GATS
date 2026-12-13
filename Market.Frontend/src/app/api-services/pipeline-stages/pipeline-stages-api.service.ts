import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CreatedResponse } from '../../core/models/created-response';
import {
  ListPipelineStagesQueryDto,
  PipelineStageNameCommand,
  ReorderPipelineStagesCommand
} from './pipeline-stages-api.model';

/**
 * Pipeline stages of a job post. Reading: every member; changes: Owner or Recruiter (custom stages only).
 */
@Injectable({
  providedIn: 'root'
})
export class PipelineStagesApiService {
  private http = inject(HttpClient);

  private url(jobPostId: number): string {
    return `${environment.apiUrl}/JobPosts/${jobPostId}/stages`;
  }

  /** GET /JobPosts/{jobPostId}/stages */
  list(jobPostId: number): Observable<ListPipelineStagesQueryDto[]> {
    return this.http.get<ListPipelineStagesQueryDto[]>(this.url(jobPostId));
  }

  /** POST /JobPosts/{jobPostId}/stages → 201 { id }; duplicate name or limit → 409 */
  add(jobPostId: number, payload: PipelineStageNameCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.url(jobPostId), payload);
  }

  /** PUT /JobPosts/{jobPostId}/stages/{id} → 204 */
  rename(jobPostId: number, id: number, payload: PipelineStageNameCommand): Observable<void> {
    return this.http.put<void>(`${this.url(jobPostId)}/${id}`, payload);
  }

  /** PUT /JobPosts/{jobPostId}/stages/order → 204; outdated list → 409 */
  reorder(jobPostId: number, payload: ReorderPipelineStagesCommand): Observable<void> {
    return this.http.put<void>(`${this.url(jobPostId)}/order`, payload);
  }

  /** DELETE /JobPosts/{jobPostId}/stages/{id} → 204 */
  delete(jobPostId: number, id: number): Observable<void> {
    return this.http.delete<void>(`${this.url(jobPostId)}/${id}`);
  }
}
