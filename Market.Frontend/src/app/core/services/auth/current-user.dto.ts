import { CompanyRole } from '../../../api-services/companies/companies-api.model';

export interface CurrentUserDto {
  userId: number;
  email: string;
  /** platform administrator */
  isAdmin: boolean;
  /** active company from the token; null for users without a company */
  companyId: number | null;
  /** role in the active company (for menus only – the API checks it again on every request) */
  companyRole: CompanyRole | null;
  tokenVersion: number;
}
