import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

// === QUERIES (READ) ===

/**
 * Query parameters for GET /LicensePlans (Admin)
 * Corresponds to: ListLicensePlansQuery.cs
 */
export class ListLicensePlansRequest extends BasePagedQuery {
  /** search by name */
  search?: string | null;
  /** true = active only, false = inactive only, null = all */
  isActive?: boolean | null;
  /** true = free only, false = paid only, null = all */
  isFree?: boolean | null;
}

/**
 * Response item for GET /LicensePlans (ordered by sortOrder, then id)
 * Corresponds to: ListLicensePlansQueryDto.cs
 */
export interface ListLicensePlansQueryDto {
  id: number;
  name: string;
  price: number;
  /** e.g. "EUR" */
  priceCurrencyCode: string;
  durationDays: number;
  /** null = unlimited */
  maxActiveJobPosts: number | null;
  isFree: boolean;
  isActive: boolean;
  sortOrder: number;
}

export type ListLicensePlansResponse = PageResult<ListLicensePlansQueryDto>;

/**
 * Response for GET /LicensePlans/{id}
 * Corresponds to: GetLicensePlanByIdQueryDto.cs
 */
export interface GetLicensePlanByIdQueryDto extends ListLicensePlansQueryDto {
  description: string | null;
  priceCurrencyId: number;
}

// === COMMANDS (WRITE) ===

/**
 * Body of POST /LicensePlans and PUT /LicensePlans/{id} (Admin)
 * Corresponds to: LicensePlanCommandBase.cs (CreateLicensePlanCommand, UpdateLicensePlanCommand)
 * Taken name or a second free plan → 409; unknown currency → 404.
 */
export interface UpsertLicensePlanCommand {
  name: string;
  description: string | null;
  /** 0 for a free plan, > 0 otherwise; at most 2 decimals */
  price: number;
  priceCurrencyId: number;
  durationDays: number;
  /** null = unlimited */
  maxActiveJobPosts: number | null;
  isFree: boolean;
  isActive: boolean;
  sortOrder: number;
}
