import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { LicenseOfferDto, ListLicenseOffersQueryDto } from '../../../api-services/licenses/licenses-api.model';
import { LicensesApiService } from '../../../api-services/licenses/licenses-api.service';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { currencyLabel } from '../../../core/locale/currency-label';

/**
 * Plans page of the company owner (/company/plans): active plans with prices in the chosen currency
 * (KM, EUR or USD) and a summary of the chosen plan before payment. The currency can be changed at
 * any time; the price is recalculated on the server with the rate valid now. The chosen currency and
 * plan are kept in the URL (?currency=EUR&plan=2), so the page can be refreshed or shared.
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

  /** BAM is shown as KM (see currencyLabel) */
  readonly currencyLabel = currencyLabel;

  offers: ListLicenseOffersQueryDto | null = null;
  currency = 'BAM';
  selectedPlanId: number | null = null;
  isLoading = false;
  errorMessage: string | null = null;

  ngOnInit(): void {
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
}
