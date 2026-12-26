import { LoginCommandDto } from '../auth/auth-api.model';

// === COMMANDS (WRITE) ===

/**
 * Command for POST /Companies/register (anonymous)
 * Corresponds to: RegisterCompanyCommand.cs
 * Unknown industry/city → 404, owner email already registered → 409, invalid fields → 400 with field errors.
 */
export interface RegisterCompanyCommand {
  // company
  companyName: string;
  /** id from GET /Lookups (industries) */
  industryId: number;
  employeeCount: number;
  /** id from GET /Lookups (cities) */
  cityId: number;
  companyAddress: string;
  /** contact email of the company (not a login) */
  companyEmail: string;
  companyPhone?: string | null;
  /** absolute http(s) address */
  website?: string | null;

  // owner account
  firstname: string;
  lastname: string;
  /** login email of the owner */
  email: string;
  password: string;
  phone?: string | null;
}

/**
 * Response for POST /Companies/register → 201: owner tokens (same shape as login) + the new company
 * Corresponds to: RegisterCompanyCommandDto.cs
 */
export interface RegisterCompanyCommandDto extends LoginCommandDto {
  companyId: number;
  /** generated from the name, e.g. "celik-d-o-o" */
  companySlug: string;
}

// === ROLES ===

/**
 * Role of a member inside a company (numbers as in CompanyRole.cs; the JWT claim has the name, e.g. "Owner").
 */
export enum CompanyRole {
  Owner = 1,
  Recruiter = 2,
  Viewer = 3
}

/** Maps the "company_role" claim ("Owner") to the enum; unknown value → null. */
export function parseCompanyRole(value: string | null | undefined): CompanyRole | null {
  switch (value) {
    case 'Owner': return CompanyRole.Owner;
    case 'Recruiter': return CompanyRole.Recruiter;
    case 'Viewer': return CompanyRole.Viewer;
    default: return null;
  }
}

// === QUERIES (READ) ===

/**
 * Response item of GET /Companies/my (companies of the current user)
 * Corresponds to: GetMyCompaniesQueryDto.cs
 */
export interface GetMyCompaniesQueryDto {
  companyId: number;
  name: string;
  slug: string;
  role: CompanyRole;
  /** the company the current access token is issued for */
  isActive: boolean;
}

/**
 * Response of GET /Companies/current (any member of the active company)
 * Corresponds to: GetCurrentCompanyQueryDto.cs
 */
export interface GetCurrentCompanyQueryDto {
  id: number;
  name: string;
  slug: string;
  description: string | null;
  mission: string | null;
  vision: string | null;
  industryId: number;
  industryName: string;
  employeeCount: number;
  foundedYear: number | null;
  website: string | null;
  email: string;
  phone: string | null;
  address: string;
  cityId: number;
  cityName: string;
  /** role from the database (not from the token) */
  myRole: CompanyRole;
}

// === COMMANDS (WRITE) ===

/**
 * Command for POST /Companies/switch → new tokens (same shape as login)
 * Corresponds to: SwitchCompanyCommand.cs
 */
export interface SwitchCompanyCommand {
  companyId: number;
  /** current refresh token; the server revokes it */
  refreshToken: string;
}

/**
 * Command for PUT /Companies/current (Owner only) → 204
 * Corresponds to: UpdateCurrentCompanyCommand.cs
 */
export interface UpdateCurrentCompanyCommand {
  name: string;
  industryId: number;
  employeeCount: number;
  foundedYear: number | null;
  cityId: number;
  address: string;
  email: string;
  phone: string | null;
  website: string | null;
  description: string | null;
  mission: string | null;
  vision: string | null;
}

/**
 * GET /Companies/settings (any member). Corresponds to: GetCompanySettingsQueryDto.cs
 * Email templates are plain text with the placeholders {ime}, {oglas} and {firma}.
 */
export interface GetCompanySettingsQueryDto {
  defaultCurrencyId: number;
  applicationReceivedEmailTemplate: string;
  hiredEmailTemplate: string;
  rejectedEmailTemplate: string;
  defaultApplicationReceivedEmailTemplate: string;
  defaultHiredEmailTemplate: string;
  defaultRejectedEmailTemplate: string;
}

/** PUT /Companies/settings (Owner only). Corresponds to: UpdateCompanySettingsCommand.cs */
export interface UpdateCompanySettingsCommand {
  defaultCurrencyId: number;
  applicationReceivedEmailTemplate: string;
  hiredEmailTemplate: string;
  rejectedEmailTemplate: string;
}

/** GET /Companies/dashboard (any member). Corresponds to: GetCompanyDashboardQueryDto.cs */
export interface GetCompanyDashboardQueryDto {
  openJobPosts: number;
  newApplicationsLast7Days: number;
  /** null when nobody was hired yet */
  averageDaysToHire: number | null;
  appliedCount: number;
  customStagesCount: number;
  hiredCount: number;
  rejectedCount: number;
  /** null = the company has no valid license */
  licensePlanName: string | null;
  licenseEndsAtUtc: string | null;
}
