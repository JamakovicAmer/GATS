import { Component, DestroyRef, inject, Input, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { TranslateService } from '@ngx-translate/core';
import { ApplicationRatingsDto } from '../../../../api-services/applications/applications-api.model';
import { ApplicationsApiService } from '../../../../api-services/applications/applications-api.service';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../../core/services/toaster.service';

/**
 * Rating on the application page: average of all members for everyone,
 * five stars for Owner and Recruiter to set or change their own score.
 */
@Component({
  selector: 'app-application-rating',
  standalone: false,
  templateUrl: './application-rating.component.html',
  styleUrl: './application-rating.component.scss'
})
export class ApplicationRatingComponent implements OnInit {
  private api = inject(ApplicationsApiService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  @Input({ required: true }) applicationId!: number;
  @Input() canWrite = false;

  readonly stars = [1, 2, 3, 4, 5];
  ratings: ApplicationRatingsDto | null = null;
  isSaving = false;

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.api
      .getRatings(this.applicationId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (ratings) => (this.ratings = ratings),
        error: (err) => this.toaster.error(getErrorMessage(err))
      });
  }

  rate(score: number): void {
    if (!this.canWrite || this.isSaving) {
      return;
    }

    this.isSaving = true;
    this.api
      .rate(this.applicationId, score)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSaving = false;
          this.toaster.success(this.translate.instant('APPLICATION.RATING_SAVED'));
          this.load();
        },
        error: (err) => {
          this.isSaving = false;
          this.toaster.error(getErrorMessage(err));
        }
      });
  }
}
