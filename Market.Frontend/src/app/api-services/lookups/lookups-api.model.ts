// === QUERIES (READ) ===

/**
 * One value of a lookup list (id + display name).
 * Corresponds to: LookupItemDto in GetLookupsQueryDto.cs
 */
export interface LookupItemDto {
  id: number;
  name: string;
}

/**
 * City with its country.
 * Corresponds to: CityLookupDto in GetLookupsQueryDto.cs
 */
export interface CityLookupDto {
  id: number;
  name: string;
  /** ISO 3166-1 alpha-2, e.g. "BA" */
  countryCode: string;
}

/**
 * Response for GET /Lookups (anonymous) – all lists for dropdowns and filters, already ordered for display
 * Corresponds to: GetLookupsQueryDto.cs
 */
export interface GetLookupsQueryDto {
  /** ordered by country, then by name */
  cities: CityLookupDto[];
  industries: LookupItemDto[];
  jobCategories: LookupItemDto[];
  employmentTypes: LookupItemDto[];
  /** from the least to the most senior level */
  seniorityLevels: LookupItemDto[];
  workModes: LookupItemDto[];
}
