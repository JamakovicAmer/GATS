import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { GetApplicationByIdQueryDto, GetJobBoardQueryDto } from './applications-api.model';

/**
 * Applications of the active company: the board of a job post and moving applications between stages.
 */
@Injectable({
  providedIn: 'root'
})
export class ApplicationsApiService {
  private http = inject(HttpClient);

  /** GET /JobPosts/{jobPostId}/board */
  getBoard(jobPostId: number): Observable<GetJobBoardQueryDto> {
    return this.http.get<GetJobBoardQueryDto>(`${environment.apiUrl}/JobPosts/${jobPostId}/board`);
  }

  /** GET /Applications/{id} */
  getById(id: number): Observable<GetApplicationByIdQueryDto> {
    return this.http.get<GetApplicationByIdQueryDto>(`${environment.apiUrl}/Applications/${id}`);
  }

  /**
   * GET /Applications/{id}/cv as a Blob. The request goes through HttpClient (with the access token),
   * because the CV has no public URL that a plain link could open.
   */
  downloadCv(id: number): Observable<Blob> {
    return this.http.get(`${environment.apiUrl}/Applications/${id}/cv`, { responseType: 'blob' });
  }

  /** PUT /Applications/{id}/stage → 204; Hired, Rejected or an archived post → 409 */
  moveToStage(applicationId: number, stageId: number): Observable<void> {
    return this.http.put<void>(`${environment.apiUrl}/Applications/${applicationId}/stage`, { stageId });
  }
}
