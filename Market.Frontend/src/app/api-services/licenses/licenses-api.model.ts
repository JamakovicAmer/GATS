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

/**
 * Response of GET /Licenses/current (every company member)
 * Corresponds to: GetCurrentLicenseQueryDto.cs
 */
export interface GetCurrentLicenseQueryDto {
  /** null = no valid license, job posts cannot be published */
  license: CurrentLicenseDto | null;
  /** the company already had the free plan (only once per company) */
  freePlanUsed: boolean;
}

export interface CurrentLicenseDto {
  id: number;
  licensePlanId: number;
  planName: string;
  isFree: boolean;
  /** null = unlimited */
  maxActiveJobPosts: number | null;
  startsAtUtc: string;
  endsAtUtc: string;
  /** whole days left, rounded up */
  daysLeft: number;
  /** null for a free license */
  paidAmount: number | null;
  paidCurrency: string | null;
}

/**
 * Response of GET /Licenses/current/refund-preview (owner); no valid license → 404
 * Corresponds to: GetRefundPreviewQueryDto.cs
 */
export interface GetRefundPreviewQueryDto {
  licenseId: number;
  planName: string;
  isFree: boolean;
  totalDays: number;
  /** whole unused days that are refunded (the current day counts as used) */
  unusedDays: number;
  paidAmount: number;
  /** refund in the payment currency, rounded toward zero */
  refundAmount: number;
  /** null for a free license */
  currency: string | null;
}

// === COMMANDS (WRITE) ===

/**
 * Body of POST /Licenses/purchase (owner) – simulated payment
 * Corresponds to: PurchaseLicenseCommand.cs
 * Already a valid license, a free plan or a changed price → 409.
 */
export interface PurchaseLicenseCommand {
  licensePlanId: number;
  /** BAM, EUR or USD */
  currency: string;
  /** the amount the owner confirmed; if the price changed meanwhile the API returns 409 */
  expectedAmount: number;
}

/** Response of POST /Licenses/activate-free (201); already used or a valid license exists → 409 */
export interface ActivateFreeLicenseCommandDto {
  licenseId: number;
  planName: string;
  endsAtUtc: string;
}

/** Response of POST /Licenses/purchase (201) */
export interface PurchaseLicenseCommandDto {
  licenseId: number;
  transactionId: number;
  /** e.g. "SIM-20261206-1A2B3C4D" */
  reference: string;
  amount: number;
  currency: string;
  endsAtUtc: string;
}

/** Response of POST /Licenses/current/cancel (owner); no valid license → 404 */
export interface CancelLicenseCommandDto {
  licenseId: number;
  unusedDays: number;
  /** 0 when nothing was paid or no whole day was left */
  refundAmount: number;
  currency: string | null;
  /** e.g. "REF-20261206-1A2B3C4D"; null when there was no refund */
  refundReference: string | null;
}
