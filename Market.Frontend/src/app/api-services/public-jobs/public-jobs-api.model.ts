import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

// === QUERIES (READ) ===

/**
 * Query parameters for GET /public/jobs (anonymous)
 * Corresponds to: SearchPublicJobPostsQuery.cs
 */
export class SearchPublicJobPostsRequest extends BasePagedQuery {
  /** words in the title */
  search?: string | null;
  cityId?: number | null;
  employmentTypeId?: number | null;
  /** part of the company name */
  company?: string | null;
  /** lowest wanted monthly salary in KM (compared after currency conversion) */
  minSalary?: number | null;
}

/**
 * One card of the public job search (newest first)
 * Corresponds to: SearchPublicJobPostsQueryDto.cs
 */
export interface SearchPublicJobPostsQueryDto {
  token: string;
  title: string;
  companyName: string;
  companyLogoUrl: string | null;
  cityName: string;
  employmentTypeName: string;
  workModeName: string;
  seniorityLevelName: string;
  /** null when the salary is not public or not set */
  salaryMin: number | null;
  salaryMax: number | null;
  salaryCurrencyCode: string | null;
  applicationDeadlineUtc: string;
  publishedAtUtc: string;
}

// === COMMANDS (WRITE) ===

/**
 * Fields of POST /public/jobs/{token}/apply (sent as multipart/form-data together with the CV)
 * Corresponds to: SubmitApplicationForm.cs / SubmitApplicationCommand.cs
 */
export interface SubmitApplicationRequest {
  firstName: string;
  lastName: string;
  email: string;
  phone: string;
  cityId: number;
  linkedInUrl: string | null;
  portfolioUrl: string | null;
  coverLetter: string;
  desiredSalaryMin: number;
  desiredSalaryMax: number;
  desiredSalaryCurrencyId: number;
  /** yyyy-MM-dd */
  availableFrom: string;
  gdprConsent: boolean;
}

/**
 * Response of POST /public/jobs/{token}/apply (201)
 * Corresponds to: SubmitApplicationCommandDto.cs
 */
export interface SubmitApplicationResult {
  jobTitle: string;
  companyName: string;
  appliedAtUtc: string;
}

export type SearchPublicJobPostsResponse = PageResult<SearchPublicJobPostsQueryDto>;

/**
 * Company summary on a public job page
 * Corresponds to: PublicCompanyDto in GetPublicJobPostQueryDto.cs
 */
export interface PublicCompanyDto {
  name: string;
  slug: string;
  description: string | null;
  industryName: string;
  cityName: string;
  employeeCount: number;
  website: string | null;
  logoUrl: string | null;
}

/**
 * Response for GET /public/jobs/{token} (anonymous)
 * Corresponds to: GetPublicJobPostQueryDto.cs
 */
export interface GetPublicJobPostQueryDto {
  token: string;
  title: string;
  description: string;
  cityName: string;
  countryCode: string;
  jobCategoryName: string;
  employmentTypeName: string;
  seniorityLevelName: string;
  workModeName: string;
  /** null when the salary is not public or not set */
  salaryMin: number | null;
  salaryMax: number | null;
  salaryCurrencyCode: string | null;
  isSalaryGross: boolean | null;
  openPositions: number;
  applicationDeadlineUtc: string;
  publishedAtUtc: string;
  company: PublicCompanyDto;
}
