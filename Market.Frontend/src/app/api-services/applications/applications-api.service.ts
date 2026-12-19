import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { GetJobBoardQueryDto } from './applications-api.model';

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

  /** PUT /Applications/{id}/stage → 204; Hired, Rejected or an archived post → 409 */
  moveToStage(applicationId: number, stageId: number): Observable<void> {
    return this.http.put<void>(`${environment.apiUrl}/Applications/${applicationId}/stage`, { stageId });
  }
}
