import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { debounceTime } from 'rxjs';
import { CityLookupDto, LookupItemDto } from '../../../api-services/lookups/lookups-api.model';
import { LookupsApiService } from '../../../api-services/lookups/lookups-api.service';
import {
  SearchPublicJobPostsQueryDto,
  SearchPublicJobPostsRequest
} from '../../../api-services/public-jobs/public-jobs-api.model';
import { PublicJobsApiService } from '../../../api-services/public-jobs/public-jobs-api.service';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { currencyLabel } from '../../../core/locale/currency-label';

/** Same limit as JobPostEntity.Constraints.MaxSalary on the backend. */
const MAX_SALARY = 1_000_000;

interface JobSearchFilters {
  search: FormControl<string>;
  company: FormControl<string>;
  cityId: FormControl<number | null>;
  employmentTypeId: FormControl<number | null>;
  minSalary: FormControl<number | null>;
}

/**
 * Public job search (/jobs) for candidates: open posts of all companies with filters and paging.
 */
@Component({
  selector: 'app-job-search',
  standalone: false,
  templateUrl: './job-search.component.html',
  styleUrl: './job-search.component.scss'
})
export class JobSearchComponent
  extends BaseListPagedComponent<SearchPublicJobPostsQueryDto, SearchPublicJobPostsRequest>
  implements OnInit
{
  private api = inject(PublicJobsApiService);
  private lookupsApi = inject(LookupsApiService);
  private destroyRef = inject(DestroyRef);

  /** BAM is shown as KM (see currencyLabel) */
  readonly currencyLabel = currencyLabel;

  readonly filters = new FormGroup<JobSearchFilters>({
    search: new FormControl('', { nonNullable: true, validators: [Validators.maxLength(100)] }),
    company: new FormControl('', { nonNullable: true, validators: [Validators.maxLength(100)] }),
    cityId: new FormControl<number | null>(null),
    employmentTypeId: new FormControl<number | null>(null),
    minSalary: new FormControl<number | null>(null, [Validators.min(0), Validators.max(MAX_SALARY)])
  });

  cities: CityLookupDto[] = [];
  employmentTypes: LookupItemDto[] = [];

  constructor() {
    super();
    this.request = new SearchPublicJobPostsRequest();
  }

  ngOnInit(): void {
    this.initList();

    this.lookupsApi
      .getAll()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (lookups) => {
          this.cities = lookups.cities;
          this.employmentTypes = lookups.employmentTypes;
        },
        // the search works without the filter options
        error: () => {}
      });

    this.filters.valueChanges
      .pipe(debounceTime(400), takeUntilDestroyed(this.destroyRef))
      .subscribe(() => {
        // invalid values (e.g. a negative salary) are shown on the field and not sent
        if (this.filters.invalid) {
          return;
        }
        const value = this.filters.getRawValue();
        const salary = value.minSalary;
        this.request.search = value.search.trim() || null;
        this.request.company = value.company.trim() || null;
        this.request.cityId = value.cityId;
        this.request.employmentTypeId = value.employmentTypeId;
        this.request.minSalary = salary === null || String(salary) === '' ? null : Number(salary);
        this.request.paging.page = 1;
        this.loadPagedData();
      });
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api
      .search(this.request)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (response) => {
          this.handlePageResult(response);
          this.stopLoading();
        },
        error: (err) => this.stopLoading(getErrorMessage(err))
      });
  }

  clearFilters(): void {
    this.filters.reset();
  }

  hasSalary(job: SearchPublicJobPostsQueryDto): boolean {
    return job.salaryMin != null || job.salaryMax != null;
  }
}
