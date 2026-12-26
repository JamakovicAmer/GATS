import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { AbstractControl, FormControl, FormGroup, ValidationErrors, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { forkJoin, Observable } from 'rxjs';
import { ListCurrenciesQueryDto } from '../../../../api-services/currencies/currencies-api.model';
import { CurrenciesApiService } from '../../../../api-services/currencies/currencies-api.service';
import { CompaniesApiService } from '../../../../api-services/companies/companies-api.service';
import { GetJobPostByIdQueryDto, UpsertJobPostCommand } from '../../../../api-services/job-posts/job-posts-api.model';
import { JobPostsApiService } from '../../../../api-services/job-posts/job-posts-api.service';
import { GetLookupsQueryDto } from '../../../../api-services/lookups/lookups-api.model';
import { LookupsApiService } from '../../../../api-services/lookups/lookups-api.service';
import { BaseFormComponent } from '../../../../core/components/base-classes/base-form-component';
import { applyServerErrors } from '../../../../core/forms/server-errors';
import { fromUtcDateIso, toUtcDateIso } from '../../../../core/forms/utc-date';
import { AppValidators, CrossFieldErrorStateMatcher } from '../../../../core/forms/validators';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { currencyLabel } from '../../../../core/locale/currency-label';
import { ToasterService } from '../../../../core/services/toaster.service';

/** Same limits as JobPostEntity.Constraints on the backend. */
export const JOB_POST_CONSTRAINTS = {
  titleMaxLength: 200,
  descriptionMaxLength: 10_000,
  maxSalary: 1_000_000,
  minOpenPositions: 1,
  maxOpenPositions: 100,
  maxDeadlineDays: 365
} as const;

/** Typed form. Control names = API field names (for applyServerErrors). */
interface JobPostForm {
  title: FormControl<string>;
  description: FormControl<string>;
  cityId: FormControl<number | null>;
  jobCategoryId: FormControl<number | null>;
  employmentTypeId: FormControl<number | null>;
  seniorityLevelId: FormControl<number | null>;
  workModeId: FormControl<number | null>;
  salaryMin: FormControl<number | null>;
  salaryMax: FormControl<number | null>;
  salaryCurrencyId: FormControl<number | null>;
  isSalaryGross: FormControl<boolean>;
  isSalaryPublic: FormControl<boolean>;
  openPositions: FormControl<number | null>;
  applicationDeadline: FormControl<Date | null>;
}

/** "Up to" may not be below "from" (both ends are optional). */
function salaryRange(group: AbstractControl): ValidationErrors | null {
  const min = group.get('salaryMin')?.value;
  const max = group.get('salaryMax')?.value;
  const hasMin = min !== null && min !== undefined && String(min) !== '';
  const hasMax = max !== null && max !== undefined && String(max) !== '';
  return hasMin && hasMax && Number(max) < Number(min) ? { salaryRange: true } : null;
}

/**
 * Add and edit a job post (/company/jobs/add, /company/jobs/:id/edit), Owner and Recruiter only.
 * A new post is saved as a draft; publishing comes with the license check.
 */
@Component({
  selector: 'app-job-post-upsert',
  standalone: false,
  templateUrl: './job-post-upsert.component.html',
  styleUrl: './job-post-upsert.component.scss'
})
export class JobPostUpsertComponent
  extends BaseFormComponent<GetJobPostByIdQueryDto, FormGroup<JobPostForm>>
  implements OnInit
{
  private api = inject(JobPostsApiService);
  private lookupsApi = inject(LookupsApiService);
  private currenciesApi = inject(CurrenciesApiService);
  private companiesApi = inject(CompaniesApiService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  protected readonly limits = JOB_POST_CONSTRAINTS;
  /** BAM is shown as KM (see currencyLabel) */
  readonly currencyLabel = currencyLabel;
  readonly salaryMatcher = new CrossFieldErrorStateMatcher('salaryRange');

  /** the datepicker offers today up to one year ahead (the backend checks the same range) */
  readonly minDeadline = new Date(new Date().setHours(0, 0, 0, 0));
  readonly maxDeadline = new Date(new Date(this.minDeadline).setDate(this.minDeadline.getDate() + JOB_POST_CONSTRAINTS.maxDeadlineDays));

  lookups: GetLookupsQueryDto | null = null;
  currencies: ListCurrenciesQueryDto[] = [];
  postId: number | null = null;

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    this.postId = id ? Number(id) : null;

    this.form = this.createForm();

    forkJoin({
      lookups: this.lookupsApi.getAll(),
      currencies: this.currenciesApi.list(),
      settings: this.companiesApi.getSettings()
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: ({ lookups, currencies, settings }) => {
          this.lookups = lookups;
          this.currencies = currencies;
          // new post: the default currency from the company settings (KM until the owner changes it)
          if (!this.postId && this.form.controls.salaryCurrencyId.value == null) {
            this.form.controls.salaryCurrencyId.setValue(settings.defaultCurrencyId);
          }
        },
        error: (err) => (this.errorMessage = getErrorMessage(err))
      });

    this.initForm(this.postId !== null);
  }

  protected loadData(): void {
    this.startLoading();

    this.api
      .getById(this.postId!)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (post) => {
          this.model = post;
          this.form.setValue({
            title: post.title,
            description: post.description,
            cityId: post.cityId,
            jobCategoryId: post.jobCategoryId,
            employmentTypeId: post.employmentTypeId,
            seniorityLevelId: post.seniorityLevelId,
            workModeId: post.workModeId,
            salaryMin: post.salaryMin,
            salaryMax: post.salaryMax,
            salaryCurrencyId: post.salaryCurrencyId,
            isSalaryGross: post.isSalaryGross,
            isSalaryPublic: post.isSalaryPublic,
            openPositions: post.openPositions,
            applicationDeadline: fromUtcDateIso(post.applicationDeadlineUtc)
          });
          this.stopLoading();
        },
        error: (err) => {
          this.stopLoading();
          this.toaster.error(getErrorMessage(err));
          this.router.navigate(['/company/jobs']);
        }
      });
  }

  protected save(): void {
    if (this.isLoading) {
      return;
    }

    const value = this.form.getRawValue();
    const command: UpsertJobPostCommand = {
      title: value.title.trim(),
      description: value.description.trim(),
      cityId: value.cityId!,
      jobCategoryId: value.jobCategoryId!,
      employmentTypeId: value.employmentTypeId!,
      seniorityLevelId: value.seniorityLevelId!,
      workModeId: value.workModeId!,
      salaryMin: this.optionalNumber(value.salaryMin),
      salaryMax: this.optionalNumber(value.salaryMax),
      salaryCurrencyId: value.salaryCurrencyId!,
      isSalaryGross: value.isSalaryGross,
      isSalaryPublic: value.isSalaryPublic,
      openPositions: Number(value.openPositions),
      applicationDeadline: toUtcDateIso(value.applicationDeadline)!
    };

    const request$: Observable<unknown> = this.isEditMode
      ? this.api.update(this.postId!, command)
      : this.api.create(command);

    this.startLoading();
    request$.subscribe({
      next: () => {
        this.stopLoading();
        this.toaster.success(this.translate.instant('JOB_POSTS.SAVED'));
        this.router.navigate(['/company/jobs']);
      },
      error: (err) => this.stopLoading(applyServerErrors(this.form, err))
    });
  }

  /** empty field → null */
  private optionalNumber(value: number | null): number | null {
    return value === null || value === undefined || String(value) === '' ? null : Number(value);
  }

  private createForm(): FormGroup<JobPostForm> {
    const l = this.limits;
    const salary = [Validators.min(0), Validators.max(l.maxSalary), AppValidators.maxDecimals(2)];
    return new FormGroup<JobPostForm>(
      {
        title: new FormControl('', {
          nonNullable: true,
          validators: [Validators.required, Validators.maxLength(l.titleMaxLength)]
        }),
        description: new FormControl('', {
          nonNullable: true,
          validators: [Validators.required, Validators.maxLength(l.descriptionMaxLength)]
        }),
        cityId: new FormControl<number | null>(null, [Validators.required]),
        jobCategoryId: new FormControl<number | null>(null, [Validators.required]),
        employmentTypeId: new FormControl<number | null>(null, [Validators.required]),
        seniorityLevelId: new FormControl<number | null>(null, [Validators.required]),
        workModeId: new FormControl<number | null>(null, [Validators.required]),
        salaryMin: new FormControl<number | null>(null, salary),
        salaryMax: new FormControl<number | null>(null, salary),
        salaryCurrencyId: new FormControl<number | null>(null, [Validators.required]),
        isSalaryGross: new FormControl(false, { nonNullable: true }),
        isSalaryPublic: new FormControl(true, { nonNullable: true }),
        openPositions: new FormControl<number | null>(1, [
          Validators.required,
          Validators.min(l.minOpenPositions),
          Validators.max(l.maxOpenPositions),
          AppValidators.integer
        ]),
        applicationDeadline: new FormControl<Date | null>(null, [Validators.required])
      },
      { validators: salaryRange }
    );
  }
}
