import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { AbstractControl, FormControl, FormGroup, ValidationErrors, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { forkJoin } from 'rxjs';
import { ListCurrenciesQueryDto } from '../../../api-services/currencies/currencies-api.model';
import { CurrenciesApiService } from '../../../api-services/currencies/currencies-api.service';
import { CityLookupDto } from '../../../api-services/lookups/lookups-api.model';
import { LookupsApiService } from '../../../api-services/lookups/lookups-api.service';
import {
  GetPublicJobPostQueryDto,
  SubmitApplicationResult
} from '../../../api-services/public-jobs/public-jobs-api.model';
import { PublicJobsApiService } from '../../../api-services/public-jobs/public-jobs-api.service';
import { applyServerErrors } from '../../../core/forms/server-errors';
import { AppValidators, CrossFieldErrorStateMatcher } from '../../../core/forms/validators';
import { currencyLabel } from '../../../core/locale/currency-label';

/** Same limits as ApplicantEntity / ApplicationEntity.Constraints on the backend. */
export const APPLICATION_CONSTRAINTS = {
  nameMaxLength: 100,
  emailMaxLength: 200,
  urlMaxLength: 300,
  coverLetterMaxLength: 4000,
  maxSalary: 1_000_000,
  maxCvSizeBytes: 5 * 1024 * 1024,
  maxAvailableFromDays: 365
} as const;

interface ApplicationForm {
  firstName: FormControl<string>;
  lastName: FormControl<string>;
  email: FormControl<string>;
  phone: FormControl<string>;
  cityId: FormControl<number | null>;
  linkedInUrl: FormControl<string>;
  portfolioUrl: FormControl<string>;
  coverLetter: FormControl<string>;
  desiredSalaryMin: FormControl<number | null>;
  desiredSalaryMax: FormControl<number | null>;
  desiredSalaryCurrencyId: FormControl<number | null>;
  availableFrom: FormControl<Date | null>;
  gdprConsent: FormControl<boolean>;
  cv: FormControl<File | null>;
}

/** PDF only, at most 5 MB (the server also checks the content of the file). */
function cvFile(control: AbstractControl): ValidationErrors | null {
  const file = control.value as File | null;
  if (!file) {
    return null;
  }
  if (!file.name.toLowerCase().endsWith('.pdf')) {
    return { cvType: true };
  }
  return file.size > APPLICATION_CONSTRAINTS.maxCvSizeBytes ? { cvSize: true } : null;
}

function salaryRange(group: AbstractControl): ValidationErrors | null {
  const min = group.get('desiredSalaryMin')?.value;
  const max = group.get('desiredSalaryMax')?.value;
  return min != null && max != null && String(min) !== '' && String(max) !== '' && Number(max) < Number(min)
    ? { salaryRange: true }
    : null;
}

/** Calendar day for the API (yyyy-MM-dd), without a time zone shift. */
function toIsoDay(date: Date): string {
  const pad = (n: number) => String(n).padStart(2, '0');
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}`;
}

/**
 * Public application form (/jobs/:token/apply): personal data, cover letter, desired salary, start date,
 * CV (PDF) and GDPR consent. No account is needed.
 */
@Component({
  selector: 'app-job-apply',
  standalone: false,
  templateUrl: './job-apply.component.html',
  styleUrl: './job-apply.component.scss'
})
export class JobApplyComponent implements OnInit {
  private api = inject(PublicJobsApiService);
  private lookupsApi = inject(LookupsApiService);
  private currenciesApi = inject(CurrenciesApiService);
  private route = inject(ActivatedRoute);
  private destroyRef = inject(DestroyRef);

  protected readonly limits = APPLICATION_CONSTRAINTS;
  readonly currencyLabel = currencyLabel;
  readonly salaryMatcher = new CrossFieldErrorStateMatcher('salaryRange');
  readonly cvMessages = { cvType: 'APPLY.CV_TYPE', cvSize: 'APPLY.CV_SIZE' };

  readonly minStart = new Date(new Date().setHours(0, 0, 0, 0));
  readonly maxStart = new Date(new Date(this.minStart).setDate(this.minStart.getDate() + APPLICATION_CONSTRAINTS.maxAvailableFromDays));

  token = '';
  post: GetPublicJobPostQueryDto | null = null;
  cities: CityLookupDto[] = [];
  currencies: ListCurrenciesQueryDto[] = [];
  isLoading = true;
  isSaving = false;
  notFound = false;
  errorMessage: string | null = null;
  result: SubmitApplicationResult | null = null;

  readonly form = new FormGroup<ApplicationForm>(
    {
      firstName: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(APPLICATION_CONSTRAINTS.nameMaxLength)] }),
      lastName: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(APPLICATION_CONSTRAINTS.nameMaxLength)] }),
      email: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required, Validators.email, Validators.maxLength(APPLICATION_CONSTRAINTS.emailMaxLength)]
      }),
      phone: new FormControl('', { nonNullable: true, validators: [Validators.required, AppValidators.phone] }),
      cityId: new FormControl<number | null>(null, [Validators.required]),
      linkedInUrl: new FormControl('', {
        nonNullable: true,
        validators: [AppValidators.absoluteHttpUrl, Validators.maxLength(APPLICATION_CONSTRAINTS.urlMaxLength)]
      }),
      portfolioUrl: new FormControl('', {
        nonNullable: true,
        validators: [AppValidators.absoluteHttpUrl, Validators.maxLength(APPLICATION_CONSTRAINTS.urlMaxLength)]
      }),
      coverLetter: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required, Validators.maxLength(APPLICATION_CONSTRAINTS.coverLetterMaxLength)]
      }),
      desiredSalaryMin: new FormControl<number | null>(null, [
        Validators.required, Validators.min(1), Validators.max(APPLICATION_CONSTRAINTS.maxSalary), AppValidators.maxDecimals(2)
      ]),
      desiredSalaryMax: new FormControl<number | null>(null, [
        Validators.required, Validators.min(1), Validators.max(APPLICATION_CONSTRAINTS.maxSalary), AppValidators.maxDecimals(2)
      ]),
      desiredSalaryCurrencyId: new FormControl<number | null>(null, [Validators.required]),
      availableFrom: new FormControl<Date | null>(null, [Validators.required]),
      gdprConsent: new FormControl(false, { nonNullable: true, validators: [Validators.requiredTrue] }),
      cv: new FormControl<File | null>(null, [Validators.required, cvFile])
    },
    { validators: salaryRange }
  );

  ngOnInit(): void {
    this.token = this.route.snapshot.paramMap.get('token') ?? '';

    forkJoin({
      post: this.api.getByToken(this.token),
      lookups: this.lookupsApi.getAll(),
      currencies: this.currenciesApi.list()
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: ({ post, lookups, currencies }) => {
          this.post = post;
          this.cities = lookups.cities;
          this.currencies = currencies;
          // the salary of the post is a good default currency for the wish of the candidate
          const postCurrency = currencies.find((c) => c.code === post.salaryCurrencyCode) ?? currencies.find((c) => c.isBase);
          this.form.controls.desiredSalaryCurrencyId.setValue(postCurrency?.id ?? null);
          this.isLoading = false;
        },
        error: () => {
          this.notFound = true;
          this.isLoading = false;
        }
      });
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0] ?? null;
    this.form.controls.cv.setValue(file);
    this.form.controls.cv.markAsTouched();
  }

  submit(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.isSaving) {
      return;
    }

    const v = this.form.getRawValue();
    this.isSaving = true;
    this.errorMessage = null;

    this.api
      .apply(
        this.token,
        {
          firstName: v.firstName.trim(),
          lastName: v.lastName.trim(),
          email: v.email.trim(),
          phone: v.phone.trim(),
          cityId: v.cityId!,
          linkedInUrl: v.linkedInUrl.trim() || null,
          portfolioUrl: v.portfolioUrl.trim() || null,
          coverLetter: v.coverLetter.trim(),
          desiredSalaryMin: Number(v.desiredSalaryMin),
          desiredSalaryMax: Number(v.desiredSalaryMax),
          desiredSalaryCurrencyId: v.desiredSalaryCurrencyId!,
          availableFrom: toIsoDay(v.availableFrom!),
          gdprConsent: v.gdprConsent
        },
        v.cv!
      )
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (result) => {
          this.isSaving = false;
          this.result = result;
          window.scrollTo({ top: 0 });
        },
        error: (err) => {
          this.isSaving = false;
          this.errorMessage = applyServerErrors(this.form, err);
        }
      });
  }
}
