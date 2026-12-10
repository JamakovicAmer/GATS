// Licenses of the active company (company owner only).

// === QUERIES (READ) ===

/**
 * Response of GET /Licenses/offers?currency=
 * Corresponds to: ListLicenseOffersQueryDto.cs
 */
export interface ListLicenseOffersQueryDto {
  /** currency of the offer prices, e.g. "BAM" */
  currency: string;
  /** currencies the company can pay in (BAM, EUR, USD) */
  paymentCurrencies: string[];
  plans: LicenseOfferDto[];
}

export interface LicenseOfferDto {
  id: number;
  name: string;
  description: string | null;
  durationDays: number;
  /** null = unlimited */
  maxActiveJobPosts: number | null;
  isFree: boolean;
  /** price as defined on the plan, e.g. 50 */
  planPrice: number;
  /** e.g. "EUR" */
  planCurrency: string;
  /** price in the chosen currency (rounded to its decimal places) */
  price: number;
  /** applied rate plan currency → chosen currency */
  rate: number;
  /** ISO (UTC), since when the applied rate is valid */
  rateDateUtc: string;
}
