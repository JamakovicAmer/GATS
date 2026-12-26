import { Component, DestroyRef, inject, Input, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { filter, switchMap } from 'rxjs';
import { ApplicationNoteDto } from '../../../../api-services/applications/applications-api.model';
import { ApplicationsApiService } from '../../../../api-services/applications/applications-api.service';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../../core/services/toaster.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';

/** Same limit as ApplicationNoteEntity.Constraints.TextMaxLength on the backend. */
export const NOTE_MAX_LENGTH = 2000;

/**
 * Internal notes on the application page. Every member reads them; Owner and Recruiter write (canWrite),
 * the author or the Owner deletes (canDelete comes from the server for each note).
 */
@Component({
  selector: 'app-application-notes',
  standalone: false,
  templateUrl: './application-notes.component.html',
  styleUrl: './application-notes.component.scss'
})
export class ApplicationNotesComponent implements OnInit {
  private api = inject(ApplicationsApiService);
  private dialog = inject(DialogHelperService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  @Input({ required: true }) applicationId!: number;
  @Input() canWrite = false;

  readonly maxLength = NOTE_MAX_LENGTH;
  readonly text = new FormControl('', {
    nonNullable: true,
    validators: [Validators.required, Validators.maxLength(NOTE_MAX_LENGTH), (c) => (c.value.trim() ? null : { required: true })]
  });

  notes: ApplicationNoteDto[] = [];
  isLoading = true;
  isSaving = false;

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.api
      .getNotes(this.applicationId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (notes) => {
          this.notes = notes;
          this.isLoading = false;
        },
        error: (err) => {
          this.toaster.error(getErrorMessage(err));
          this.isLoading = false;
        }
      });
  }

  add(): void {
    this.text.markAsTouched();
    if (this.text.invalid || this.isSaving) {
      return;
    }

    this.isSaving = true;
    this.api
      .addNote(this.applicationId, this.text.value.trim())
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSaving = false;
          this.text.reset();
          this.toaster.success(this.translate.instant('APPLICATION.NOTE_ADDED'));
          this.load();
        },
        error: (err) => {
          this.isSaving = false;
          this.toaster.error(getErrorMessage(err));
        }
      });
  }

  remove(note: ApplicationNoteDto): void {
    this.dialog
      .confirm('APPLICATION.NOTE_DELETE_TITLE', 'APPLICATION.NOTE_DELETE_CONFIRM')
      .pipe(
        filter((result) => result?.button === DialogButton.YES),
        switchMap(() => this.api.deleteNote(note.id)),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe({
        next: () => {
          this.notes = this.notes.filter((n) => n.id !== note.id);
          this.toaster.success(this.translate.instant('APPLICATION.NOTE_DELETED'));
        },
        error: (err) => this.toaster.error(getErrorMessage(err))
      });
  }
}
