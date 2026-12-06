import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { RegisterCompanyCommand } from '../../../api-services/companies/companies-api.model';
import { CityLookupDto, LookupItemDto } from '../../../api-services/lookups/lookups-api.model';
import { LookupsApiService } from '../../../api-services/lookups/lookups-api.service';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { applyServerErrors } from '../../../core/forms/server-errors';
import {
  AppValidators,
  CrossFieldErrorStateMatcher,
  PASSWORD_MIN_LENGTH
} from '../../../core/forms/validators';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { AuthFacadeService } from '../../../core/services/auth/auth-facade.service';
import { CurrentUserService } from '../../../core/services/auth/current-user.service';
import { ToasterService } from '../../../core/services/toaster.service';
import { USER_CONSTRAINTS } from '../../account/user-constraints';
import { COMPANY_CONSTRAINTS } from './company-constraints';

/** Typed form. Control names = API field names (for applyServerErrors). */
interface RegisterCompanyForm {
  // company
  companyName: FormControl<string>;
  industryId: FormControl<number | null>;
  employeeCount: FormControl<number | null>;
  cityId: FormControl<number | null>;
  companyAddress: FormControl<string>;
  companyEmail: FormControl<string>;
  companyPhone: FormControl<string>;
  website: FormControl<string>;
  // owner account
  firstname: FormControl<string>;
  lastname: FormControl<string>;
  email: FormControl<string>;
  password: FormControl<string>;
  /** frontend only – not sent */
  confirmPassword: FormControl<string>;
  phone: FormControl<string>;
}

/**
 * Company registration (/auth/register-company): the company and its owner account in one form.
 *
 * - industries and cities come from GET /Lookups; while they load the form shows a spinner,
 *   and if loading fails the page offers "Try again"
 * - the same rules as the backend validator (lengths, email, phone, http(s) website, password)
 * - the backend checks what needs the database: unknown industry/city (404) and a taken owner email (409);
 *   those messages are shown in the banner above the form
 * - the backend returns the owner's tokens, so the owner is logged in right away
 */
@Component({
  selector: 'app-register-company',
  standalone: false,
  templateUrl: './register-company.component.html',
  styleUrl: './register-company.component.scss'
})
export class RegisterCompanyComponent extends BaseComponent implements OnInit {
  private auth = inject(AuthFacadeService);
  private lookupsApi = inject(LookupsApiService);
  private currentUser = inject(CurrentUserService);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  private readonly user = USER_CONSTRAINTS;
  protected readonly company = COMPANY_CONSTRAINTS;
  protected readonly passwordMinLength = PASSWORD_MIN_LENGTH;
  protected readonly passwordMatcher = new CrossFieldErrorStateMatcher('passwordMismatch');

  industries: LookupItemDto[] = [];
  cities: CityLookupDto[] = [];
  isLoadingLookups = false;
  lookupsError: string | null = null;

  readonly form = new FormGroup<RegisterCompanyForm>(
    {
      companyName: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required, Validators.maxLength(this.company.nameMaxLength)]
      }),
      industryId: new FormControl<number | null>(null, { validators: [Validators.required] }),
      employeeCount: new FormControl<number | null>(null, {
        validators: [
          Validators.required,
          Validators.min(this.company.minEmployeeCount),
          Validators.max(this.company.maxEmployeeCount),
          AppValidators.integer
        ]
      }),
      cityId: new FormControl<number | null>(null, { validators: [Validators.required] }),
      companyAddress: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required, Validators.maxLength(this.company.addressMaxLength)]
      }),
      companyEmail: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required, Validators.email, Validators.maxLength(this.company.emailMaxLength)]
      }),
      companyPhone: new FormControl('', {
        nonNullable: true,
        validators: [Validators.maxLength(this.company.phoneMaxLength), AppValidators.phone]
      }),
      website: new FormControl('', {
        nonNullable: true,
        validators: [Validators.maxLength(this.company.websiteMaxLength), AppValidators.absoluteHttpUrl]
      }),
      firstname: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required, Validators.maxLength(this.user.firstnameMaxLength)]
      }),
      lastname: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required, Validators.maxLength(this.user.lastnameMaxLength)]
      }),
      email: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required, Validators.email, Validators.maxLength(this.user.emailMaxLength)]
      }),
      password: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required, AppValidators.password]
      }),
      confirmPassword: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required]
      }),
      phone: new FormControl('', {
        nonNullable: true,
        validators: [Validators.maxLength(this.user.phoneMaxLength), AppValidators.phone]
      })
    },
    { validators: AppValidators.passwordsMatch('password', 'confirmPassword') }
  );

  ngOnInit(): void {
    this.loadLookups();
  }

  loadLookups(): void {
    this.isLoadingLookups = true;
    this.lookupsError = null;

    this.lookupsApi
      .getAll()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (lookups) => {
          this.industries = lookups.industries;
          this.cities = lookups.cities;
          this.isLoadingLookups = false;
        },
        error: (err) => {
          this.isLoadingLookups = false;
          this.lookupsError = getErrorMessage(err);
        }
      });
  }

  onSubmit(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.isLoading) {
      return;
    }

    const value = this.form.getRawValue();
    const payload: RegisterCompanyCommand = {
      companyName: value.companyName.trim(),
      industryId: value.industryId!,
      employeeCount: Number(value.employeeCount),
      cityId: value.cityId!,
      companyAddress: value.companyAddress.trim(),
      companyEmail: value.companyEmail.trim(),
      // empty optional field → null
      companyPhone: value.companyPhone.trim() || null,
      website: value.website.trim() || null,
      firstname: value.firstname.trim(),
      lastname: value.lastname.trim(),
      email: value.email.trim(),
      password: value.password,
      phone: value.phone.trim() || null
    };

    this.startLoading();
    this.auth.registerCompany(payload).subscribe({
      next: () => {
        this.stopLoading();
        this.toaster.success(
          this.translate.instant('AUTH.REGISTER_COMPANY.SUCCESS', { name: payload.companyName }),
          5000
        );
        this.router.navigate([this.currentUser.getDefaultRoute()]);
      },
      error: (err) => this.stopLoading(applyServerErrors(this.form, err))
    });
  }
}
