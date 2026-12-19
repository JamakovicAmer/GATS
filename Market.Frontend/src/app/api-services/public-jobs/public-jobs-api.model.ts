// === QUERIES (READ) ===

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
