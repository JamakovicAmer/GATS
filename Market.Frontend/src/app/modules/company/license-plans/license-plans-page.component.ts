import { formatNumber } from '@angular/common';
import { Component, DestroyRef, inject, LOCALE_ID, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { filter, switchMap, tap } from 'rxjs';
import {
  CurrentLicenseDto,
  LicenseOfferDto,
  ListLicenseOffersQueryDto
} from '../../../api-services/licenses/licenses-api.model';
import { LicensesApiService } from '../../../api-services/licenses/licenses-api.service';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { currencyLabel } from '../../../core/locale/currency-label';
import { ToasterService } from '../../../core/services/toaster.service';
import { DialogButton, DialogType } from '../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';

/**
 * Plans page of the company owner (/company/plans): active plans with prices in the chosen currency
 * (KM, EUR or USD) and a summary of the chosen plan before payment. The currency can be changed at
 * any time; the price is recalculated on the server with the rate valid now. The chosen currency and
 * plan are kept in the URL (?currency=EUR&plan=2), so the page can be refreshed or shared.
 * Payment is simulated: after a confirmation dialog the license is active at once.
 */
@Component({
  selector: 'app-license-plans-page',
  standalone: false,
  templateUrl: './license-plans-page.component.html',
  styleUrl: './license-plans-page.component.scss'
})
export class LicensePlansPageComponent implements OnInit {
  private api = inject(LicensesApiService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private destroyRef = inject(DestroyRef);
  private dialogHelper = inject(DialogHelperService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private locale = inject(LOCALE_ID);

  /** BAM is shown as KM (see currencyLabel) */
  readonly currencyLabel = currencyLabel;

  /** valid license of the company; while there is one, no other plan can be bought */
  currentLicense: CurrentLicenseDto | null = null;
  /** the free plan can be activated only once per company */
  freePlanUsed = false;
  isPaying = false;

  offers: ListLicenseOffersQueryDto | null = null;
  currency = 'BAM';
  selectedPlanId: number | null = null;
  isLoading = false;
  errorMessage: string | null = null;

  ngOnInit(): void {
    this.loadCurrentLicense();

    this.route.queryParamMap.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((params) => {
      const currency = params.get('currency')?.toUpperCase() || 'BAM';
      const plan = params.get('plan');
      this.selectedPlanId = plan ? Number(plan) : null;

      if (currency !== this.currency || !this.offers) {
        this.currency = currency;
        this.loadOffers();
      }
    });
  }

  get selectedPlan(): LicenseOfferDto | null {
    return this.offers?.plans.find((p) => p.id === this.selectedPlanId) ?? null;
  }

  loadOffers(): void {
    this.isLoading = true;
    this.errorMessage = null;

    this.api
      .getOffers(this.currency)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (offers) => {
          this.offers = offers;
          this.isLoading = false;
        },
        error: (err) => {
          this.isLoading = false;
          this.errorMessage = getErrorMessage(err);
        }
      });
  }

  loadCurrentLicense(): void {
    this.api
      .getCurrent()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (result) => {
          this.currentLicense = result.license;
          this.freePlanUsed = result.freePlanUsed;
        },
        error: (err) => this.toaster.error(getErrorMessage(err))
      });
  }

  /** Confirmation dialog, then the simulated payment with the amount the owner saw. */
  pay(plan: LicenseOfferDto): void {
    const currency = this.offers!.currency;
    const amount = plan.price;

    this.dialogHelper
      .confirm('LICENSES.CHECKOUT.CONFIRM_TITLE', 'LICENSES.CHECKOUT.CONFIRM_MESSAGE', {
        plan: plan.name,
        amount: this.formatAmount(amount),
        currency: currencyLabel(currency)
      }, 'payments')
      .pipe(
        filter((result) => result?.button === DialogButton.YES),
        tap(() => (this.isPaying = true)),
        switchMap(() => this.api.purchase({ licensePlanId: plan.id, currency, expectedAmount: amount }))
      )
      .subscribe({
        next: (result) => {
          this.isPaying = false;
          this.toaster.success(this.translate.instant('LICENSES.CHECKOUT.PAID', { reference: result.reference }));
          this.loadCurrentLicense();
          this.clearSelection();
        },
        error: (err) => {
          this.isPaying = false;
          this.toaster.error(getErrorMessage(err));
          // the price may have changed: show the new prices
          this.loadOffers();
        }
      });
  }

  /** Free plan: confirmation, then activation without payment. */
  activateFree(plan: LicenseOfferDto): void {
    this.dialogHelper
      .confirm('LICENSES.CHECKOUT.FREE_CONFIRM_TITLE', 'LICENSES.CHECKOUT.FREE_CONFIRM_MESSAGE', {
        plan: plan.name,
        days: plan.durationDays
      }, 'redeem')
      .pipe(
        filter((result) => result?.button === DialogButton.YES),
        tap(() => (this.isPaying = true)),
        switchMap(() => this.api.activateFree())
      )
      .subscribe({
        next: () => {
          this.isPaying = false;
          this.toaster.success(this.translate.instant('LICENSES.CHECKOUT.FREE_ACTIVATED'));
          this.loadCurrentLicense();
          this.clearSelection();
        },
        error: (err) => {
          this.isPaying = false;
          this.toaster.error(getErrorMessage(err));
          this.loadCurrentLicense();
        }
      });
  }

  /**
   * Cancel the current license: first the refund preview from the server (the same calculation as the
   * cancellation), then a warning dialog with the amount, then the cancellation.
   */
  cancelLicense(): void {
    this.isPaying = true;
    this.api
      .getRefundPreview()
      .pipe(
        switchMap((preview) => {
          this.isPaying = false;
          const messageKey = preview.refundAmount > 0
            ? 'LICENSES.CANCEL.MESSAGE_REFUND'
            : 'LICENSES.CANCEL.MESSAGE_NO_REFUND';
          return this.dialogHelper.open({
            type: DialogType.WARNING,
            titleKey: 'LICENSES.CANCEL.TITLE',
            messageKey,
            messageParams: {
              plan: preview.planName,
              days: preview.unusedDays,
              total: preview.totalDays,
              amount: this.formatAmount(preview.refundAmount),
              currency: currencyLabel(preview.currency)
            },
            icon: 'cancel',
            buttons: [{ type: DialogButton.NO }, { type: DialogButton.YES, color: 'warn' }]
          });
        }),
        filter((result) => result?.button === DialogButton.YES),
        tap(() => (this.isPaying = true)),
        switchMap(() => this.api.cancelCurrent())
      )
      .subscribe({
        next: (result) => {
          this.isPaying = false;
          this.toaster.success(
            result.refundReference
              ? this.translate.instant('LICENSES.CANCEL.DONE_REFUND', {
                  amount: this.formatAmount(result.refundAmount),
                  currency: currencyLabel(result.currency),
                  reference: result.refundReference
                })
              : this.translate.instant('LICENSES.CANCEL.DONE')
          );
          this.loadCurrentLicense();
        },
        error: (err) => {
          this.isPaying = false;
          this.toaster.error(getErrorMessage(err));
          this.loadCurrentLicense();
        }
      });
  }

  /** Free plan already used, or a valid license exists: the plan cannot be chosen. */
  canChoose(plan: LicenseOfferDto): boolean {
    return !this.currentLicense && !(plan.isFree && this.freePlanUsed);
  }

  changeCurrency(currency: string): void {
    this.updateUrl({ currency });
  }

  selectPlan(plan: LicenseOfferDto): void {
    this.updateUrl({ plan: plan.id });
  }

  clearSelection(): void {
    this.updateUrl({ plan: null });
  }

  private updateUrl(params: { currency?: string; plan?: number | null }): void {
    this.router.navigate([], {
      relativeTo: this.route,
      queryParams: params,
      queryParamsHandling: 'merge',
      replaceUrl: true
    });
  }

  /** Amount for dialog and toast texts, formatted like the number pipe (bs-BA: 1.234,56). */
  private formatAmount(value: number): string {
    return formatNumber(value, this.locale, '1.2-2');
  }
}
