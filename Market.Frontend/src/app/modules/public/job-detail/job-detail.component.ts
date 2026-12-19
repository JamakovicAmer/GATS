import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute } from '@angular/router';
import { GetPublicJobPostQueryDto } from '../../../api-services/public-jobs/public-jobs-api.model';
import { PublicJobsApiService } from '../../../api-services/public-jobs/public-jobs-api.service';
import { currencyLabel } from '../../../core/locale/currency-label';

/**
 * Public page of a job post (/jobs/:token) for candidates: job details and a company summary.
 * A post that is not open any more (closed, deadline passed, license expired) shows a "not available" message.
 */
@Component({
  selector: 'app-job-detail',
  standalone: false,
  templateUrl: './job-detail.component.html',
  styleUrl: './job-detail.component.scss'
})
export class JobDetailComponent implements OnInit {
  private api = inject(PublicJobsApiService);
  private route = inject(ActivatedRoute);
  private destroyRef = inject(DestroyRef);

  /** BAM is shown as KM (see currencyLabel) */
  readonly currencyLabel = currencyLabel;

  post: GetPublicJobPostQueryDto | null = null;
  isLoading = true;
  notFound = false;

  ngOnInit(): void {
    const token = this.route.snapshot.paramMap.get('token') ?? '';

    this.api
      .getByToken(token)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (post) => {
          this.post = post;
          this.isLoading = false;
        },
        // 404 (and a broken link) end on the same friendly message
        error: () => {
          this.notFound = true;
          this.isLoading = false;
        }
      });
  }

  get hasSalary(): boolean {
    return this.post?.salaryMin != null || this.post?.salaryMax != null;
  }
}
