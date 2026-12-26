import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ApplicationNoteDto,
  ApplicationRatingsDto,
  GetApplicationByIdQueryDto,
  GetJobBoardQueryDto,
  StageHistoryDto,
  DecideApplicationCommandDto
} from './applications-api.model';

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

  /** POST /Applications/{id}/hire – Owner or Recruiter; the applicant gets the email from the company template */
  hire(applicationId: number): Observable<DecideApplicationCommandDto> {
    return this.http.post<DecideApplicationCommandDto>(`${environment.apiUrl}/Applications/${applicationId}/hire`, null);
  }

  /** POST /Applications/{id}/reject – Owner or Recruiter; the applicant gets the email from the company template */
  reject(applicationId: number): Observable<void> {
    return this.http.post<void>(`${environment.apiUrl}/Applications/${applicationId}/reject`, null);
  }

  /** GET /Applications/{id}/history (oldest first) */
  getHistory(applicationId: number): Observable<StageHistoryDto[]> {
    return this.http.get<StageHistoryDto[]>(`${environment.apiUrl}/Applications/${applicationId}/history`);
  }

  /** GET /Applications/{id}/notes (newest first) */
  getNotes(applicationId: number): Observable<ApplicationNoteDto[]> {
    return this.http.get<ApplicationNoteDto[]>(`${environment.apiUrl}/Applications/${applicationId}/notes`);
  }

  /** POST /Applications/{id}/notes → id of the new note (Owner, Recruiter) */
  addNote(applicationId: number, text: string): Observable<number> {
    return this.http.post<number>(`${environment.apiUrl}/Applications/${applicationId}/notes`, { text });
  }

  /** DELETE /Applications/notes/{noteId} (author or Owner) */
  deleteNote(noteId: number): Observable<void> {
    return this.http.delete<void>(`${environment.apiUrl}/Applications/notes/${noteId}`);
  }

  /** GET /Applications/{id}/ratings */
  getRatings(applicationId: number): Observable<ApplicationRatingsDto> {
    return this.http.get<ApplicationRatingsDto>(`${environment.apiUrl}/Applications/${applicationId}/ratings`);
  }

  /** PUT /Applications/{id}/rating; score 1 to 5 (Owner, Recruiter), a second call changes it */
  rate(applicationId: number, score: number): Observable<void> {
    return this.http.put<void>(`${environment.apiUrl}/Applications/${applicationId}/rating`, { score });
  }

  /** PUT /Applications/{id}/stage → 204; Hired, Rejected or an archived post → 409 */
  moveToStage(applicationId: number, stageId: number): Observable<void> {
    return this.http.put<void>(`${environment.apiUrl}/Applications/${applicationId}/stage`, { stageId });
  }
}
