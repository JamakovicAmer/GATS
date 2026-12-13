import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { AbstractControl, FormControl, FormGroup, ValidationErrors } from '@angular/forms';
import { debounceTime, distinctUntilChanged, map } from 'rxjs';
import {
  ListPaymentTransactionsQueryDto,
  ListPaymentTransactionsRequest,
  PaymentTransactionType
} from '../../../api-services/licenses/licenses-api.model';
import { LicensesApiService } from '../../../api-services/licenses/licenses-api.service';
import { currencyLabel } from '../../../core/locale/currency-label';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { toUtcDateIso } from '../../../core/forms/utc-date';
import { CrossFieldErrorStateMatcher } from '../../../core/forms/validators';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';

/**
 * "To" may be the same day as "from" (a one-day period), unlike AppValidators.dateRange,
 * which requires the end to be after the start. Same rule as the backend validator.
 */
function periodRange(group: AbstractControl): ValidationErrors | null {
  const from = group.get('fromUtc')?.value as Date | null;
  const to = group.get('toUtc')?.value as Date | null;
  return from instanceof Date && to instanceof Date && to.getTime() < from.getTime() ? { periodRange: true } : null;
}

interface PaymentFilters {
  type: FormControl<PaymentTransactionType | null>;
  currency: FormControl<string | null>;
  fromUtc: FormControl<Date | null>;
  toUtc: FormControl<Date | null>;
}

/**
 * Payment and refund history of the company (/company/payments, owner only):
 * search, filters (type, currency, period) and paging. Every row shows the amount in the currency
 * that was paid, the rates applied at that moment and the amount in KM.
 */
@Component({
  selector: 'app-payments',
  standalone: false,
  templateUrl: './payments.component.html',
  styleUrl: './payments.component.scss'
})
export class PaymentsComponent
  extends BaseListPagedComponent<ListPaymentTransactionsQueryDto, ListPaymentTransactionsRequest>
  implements OnInit
{
  private api = inject(LicensesApiService);
  private destroyRef = inject(DestroyRef);

  protected readonly PaymentTransactionType = PaymentTransactionType;
  readonly currencies = ['BAM', 'EUR', 'USD'];
  /** BAM is shown as KM (see currencyLabel) */
  readonly currencyLabel = currencyLabel;
  readonly displayedColumns = ['createdAtUtc', 'type', 'reference', 'plan', 'amount', 'rate', 'amountInBase', 'createdBy'];

  readonly searchControl = new FormControl('', { nonNullable: true });
  readonly filters = new FormGroup<PaymentFilters>(
    {
      type: new FormControl<PaymentTransactionType | null>(null),
      currency: new FormControl<string | null>(null),
      fromUtc: new FormControl<Date | null>(null),
      toUtc: new FormControl<Date | null>(null)
    },
    { validators: periodRange }
  );
  readonly periodMatcher = new CrossFieldErrorStateMatcher('periodRange');

  constructor() {
    super();
    this.request = new ListPaymentTransactionsRequest();
  }

  ngOnInit(): void {
    this.initList();

    this.searchControl.valueChanges
      .pipe(
        map((value) => value.trim()),
        debounceTime(400),
        distinctUntilChanged(),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe((search) => {
        this.request.search = search || null;
        this.goToFirstPage();
      });

    this.filters.valueChanges.pipe(debounceTime(100), takeUntilDestroyed(this.destroyRef)).subscribe(() => {
      // an invalid period (to before from) is not sent; the error is shown under the field
      if (this.filters.invalid) {
        return;
      }
      const value = this.filters.getRawValue();
      this.request.type = value.type;
      this.request.currency = value.currency;
      this.request.fromUtc = toUtcDateIso(value.fromUtc);
      this.request.toUtc = toUtcDateIso(value.toUtc);
      this.goToFirstPage();
    });
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api
      .listPayments(this.request)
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
    this.searchControl.setValue('');
    this.filters.reset();
  }

  private goToFirstPage(): void {
    this.request.paging.page = 1;
    this.loadPagedData();
  }
}
