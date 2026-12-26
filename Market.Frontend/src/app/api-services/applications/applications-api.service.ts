import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApplicationNoteDto, GetApplicationByIdQueryDto, GetJobBoardQueryDto } from './applications-api.model';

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

  /** PUT /Applications/{id}/stage → 204; Hired, Rejected or an archived post → 409 */
  moveToStage(applicationId: number, stageId: number): Observable<void> {
    return this.http.put<void>(`${environment.apiUrl}/Applications/${applicationId}/stage`, { stageId });
  }
}
