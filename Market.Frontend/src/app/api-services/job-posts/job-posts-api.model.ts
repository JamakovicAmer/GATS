import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

/**
 * Corresponds to: JobPostStatus.cs (sent and received as a number)
 */
export enum JobPostStatus {
  Draft = 1,
  Published = 2,
  Closed = 3,
  Archived = 4
}

// === QUERIES (READ) ===

/**
 * Query parameters for GET /JobPosts (every member of the active company)
 * Corresponds to: ListJobPostsQuery.cs
 */
export class ListJobPostsRequest extends BasePagedQuery {
  /** search by title */
  search?: string | null;
  /** null = every status except Archived */
  status?: JobPostStatus | null;
  cityId?: number | null;
  jobCategoryId?: number | null;
}

/**
 * Response item for GET /JobPosts (newest first)
 * Corresponds to: ListJobPostsQueryDto.cs
 */
export interface ListJobPostsQueryDto {
  id: number;
  title: string;
  status: JobPostStatus;
  cityName: string;
  jobCategoryName: string;
  employmentTypeName: string;
  salaryMin: number | null;
  salaryMax: number | null;
  /** ISO code, e.g. "BAM" */
  salaryCurrencyCode: string;
  openPositions: number;
  /** end of the last day for applications (UTC) */
  applicationDeadlineUtc: string;
  publishedAtUtc: string | null;
  /** part of the public link /jobs/{publicToken} (works while the post is published) */
  publicToken: string;
  createdAtUtc: string;
  createdBy: string;
}

export type ListJobPostsResponse = PageResult<ListJobPostsQueryDto>;

/**
 * Response for GET /JobPosts/{id}
 * Corresponds to: GetJobPostByIdQueryDto.cs
 */
export interface GetJobPostByIdQueryDto {
  id: number;
  title: string;
  description: string;
  status: JobPostStatus;
  cityId: number;
  cityName: string;
  jobCategoryId: number;
  jobCategoryName: string;
  employmentTypeId: number;
  employmentTypeName: string;
  seniorityLevelId: number;
  seniorityLevelName: string;
  workModeId: number;
  workModeName: string;
  salaryMin: number | null;
  salaryMax: number | null;
  salaryCurrencyId: number;
  salaryCurrencyCode: string;
  isSalaryGross: boolean;
  isSalaryPublic: boolean;
  openPositions: number;
  applicationDeadlineUtc: string;
  publishedAtUtc: string | null;
  closedAtUtc: string | null;
  publicToken: string;
  createdAtUtc: string;
  createdBy: string;
}

/**
 * Response for GET /JobPosts/publishing-status (every member)
 * Corresponds to: GetPublishingStatusQueryDto.cs
 */
export interface GetPublishingStatusQueryDto {
  hasValidLicense: boolean;
  planName: string | null;
  licenseEndsAtUtc: string | null;
  /** null = unlimited (or no license) */
  maxActiveJobPosts: number | null;
  publishedCount: number;
  canPublish: boolean;
}

// === COMMANDS (WRITE) ===

/**
 * Body of POST /JobPosts and PUT /JobPosts/{id}
 * Corresponds to: JobPostCommandBase.cs
 */
export interface UpsertJobPostCommand {
  title: string;
  description: string;
  cityId: number;
  jobCategoryId: number;
  employmentTypeId: number;
  seniorityLevelId: number;
  workModeId: number;
  salaryMin: number | null;
  salaryMax: number | null;
  salaryCurrencyId: number;
  isSalaryGross: boolean;
  isSalaryPublic: boolean;
  openPositions: number;
  /** calendar day as UTC midnight (see toUtcDateIso); applications close at the end of that day */
  applicationDeadline: string;
}
