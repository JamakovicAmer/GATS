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
