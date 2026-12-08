import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { Observable } from 'rxjs';
import { ListCurrenciesQueryDto } from '../../../../api-services/currencies/currencies-api.model';
import { CurrenciesApiService } from '../../../../api-services/currencies/currencies-api.service';
import {
  GetLicensePlanByIdQueryDto,
  UpsertLicensePlanCommand
} from '../../../../api-services/license-plans/license-plans-api.model';
import { LicensePlansApiService } from '../../../../api-services/license-plans/license-plans-api.service';
import { BaseFormComponent } from '../../../../core/components/base-classes/base-form-component';
import { applyServerErrors } from '../../../../core/forms/server-errors';
import { AppValidators } from '../../../../core/forms/validators';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../../core/services/toaster.service';

/** Same limits as LicensePlanEntity.Constraints on the backend. */
export const LICENSE_PLAN_CONSTRAINTS = {
  nameMaxLength: 50,
  descriptionMaxLength: 500,
  maxPrice: 100_000,
  minDurationDays: 1,
  maxDurationDays: 366,
  maxActiveJobPostsLimit: 10_000
} as const;

/** Typed form. Control names = API field names (for applyServerErrors). */
interface LicensePlanForm {
  name: FormControl<string>;
  description: FormControl<string>;
  isFree: FormControl<boolean>;
  price: FormControl<number | null>;
  priceCurrencyId: FormControl<number | null>;
  durationDays: FormControl<number | null>;
  /** empty = unlimited */
  maxActiveJobPosts: FormControl<number | null>;
  isActive: FormControl<boolean>;
  sortOrder: FormControl<number | null>;
}

/**
 * Add and edit a license plan (/admin/license-plans/add, /admin/license-plans/:id/edit).
 * A free plan always costs 0: while "Free" is checked the price field is set to 0 and disabled.
 * The backend also refuses a second free plan and a taken name (409, shown in the banner).
 */
@Component({
  selector: 'app-license-plan-upsert',
  standalone: false,
  templateUrl: './license-plan-upsert.component.html',
  styleUrl: './license-plan-upsert.component.scss'
})
export class LicensePlanUpsertComponent
  extends BaseFormComponent<GetLicensePlanByIdQueryDto, FormGroup<LicensePlanForm>>
  implements OnInit
{
  private api = inject(LicensePlansApiService);
  private currenciesApi = inject(CurrenciesApiService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  protected readonly limits = LICENSE_PLAN_CONSTRAINTS;

  currencies: ListCurrenciesQueryDto[] = [];
  planId: number | null = null;

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    this.planId = id ? Number(id) : null;

    this.form = this.createForm();

    // free plan → price 0 and not editable
    this.form.controls.isFree.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((isFree) => this.applyFreeState(isFree));

    this.currenciesApi
      .list()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (currencies) => {
          this.currencies = currencies;
          // new plan: EUR by default (the seeded plans are in EUR)
          if (!this.planId && this.form.controls.priceCurrencyId.value == null) {
            this.form.controls.priceCurrencyId.setValue(currencies.find((c) => c.code === 'EUR')?.id ?? null);
          }
        },
        error: (err) => (this.errorMessage = getErrorMessage(err))
      });

    this.initForm(this.planId !== null);
  }

  protected loadData(): void {
    this.startLoading();

    this.api
      .getById(this.planId!)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (plan) => {
          this.model = plan;
          this.form.setValue({
            name: plan.name,
            description: plan.description ?? '',
            isFree: plan.isFree,
            price: plan.price,
            priceCurrencyId: plan.priceCurrencyId,
            durationDays: plan.durationDays,
            maxActiveJobPosts: plan.maxActiveJobPosts,
            isActive: plan.isActive,
            sortOrder: plan.sortOrder
          });
          this.applyFreeState(plan.isFree);
          this.stopLoading();
        },
        error: (err) => {
          this.stopLoading();
          this.toaster.error(getErrorMessage(err));
          this.router.navigate(['/admin/license-plans']);
        }
      });
  }

  protected save(): void {
    if (this.isLoading) {
      return;
    }

    const value = this.form.getRawValue();
    const maxPosts = value.maxActiveJobPosts;
    const command: UpsertLicensePlanCommand = {
      name: value.name.trim(),
      description: value.description.trim() || null,
      isFree: value.isFree,
      price: value.isFree ? 0 : Number(value.price),
      priceCurrencyId: value.priceCurrencyId!,
      durationDays: Number(value.durationDays),
      // empty field → null = unlimited
      maxActiveJobPosts: maxPosts == null || String(maxPosts) === '' ? null : Number(maxPosts),
      isActive: value.isActive,
      sortOrder: Number(value.sortOrder ?? 0)
    };

    const request$: Observable<unknown> = this.isEditMode
      ? this.api.update(this.planId!, command)
      : this.api.create(command);

    this.startLoading();
    request$.subscribe({
      next: () => {
        this.stopLoading();
        this.toaster.success(this.translate.instant('LICENSE_PLANS.SAVED'));
        this.router.navigate(['/admin/license-plans']);
      },
      error: (err) => this.stopLoading(applyServerErrors(this.form, err))
    });
  }

  private applyFreeState(isFree: boolean): void {
    const price = this.form.controls.price;
    if (isFree) {
      price.setValue(0);
      price.disable({ emitEvent: false });
    } else {
      price.enable({ emitEvent: false });
    }
  }

  private createForm(): FormGroup<LicensePlanForm> {
    const l = this.limits;
    return new FormGroup<LicensePlanForm>({
      name: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required, Validators.maxLength(l.nameMaxLength)]
      }),
      description: new FormControl('', {
        nonNullable: true,
        validators: [Validators.maxLength(l.descriptionMaxLength)]
      }),
      isFree: new FormControl(false, { nonNullable: true }),
      // > 0 for a paid plan (the control is disabled for a free plan, so its validators do not run then)
      price: new FormControl<number | null>(null, [
        Validators.required,
        Validators.min(0.01),
        Validators.max(l.maxPrice),
        AppValidators.maxDecimals(2)
      ]),
      priceCurrencyId: new FormControl<number | null>(null, [Validators.required]),
      durationDays: new FormControl<number | null>(30, [
        Validators.required,
        Validators.min(l.minDurationDays),
        Validators.max(l.maxDurationDays),
        AppValidators.integer
      ]),
      maxActiveJobPosts: new FormControl<number | null>(null, [
        Validators.min(1),
        Validators.max(l.maxActiveJobPostsLimit),
        AppValidators.integer
      ]),
      isActive: new FormControl(true, { nonNullable: true }),
      sortOrder: new FormControl<number | null>(0, [Validators.required, Validators.min(0), AppValidators.integer])
    });
  }
}
