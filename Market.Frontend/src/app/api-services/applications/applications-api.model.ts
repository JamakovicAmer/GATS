import { JobPostStatus } from '../job-posts/job-posts-api.model';
import { PipelineStageType } from '../pipeline-stages/pipeline-stages-api.model';

// === ENUMS ===

/** Desired salary against the post's range. Corresponds to: SalaryFit.cs */
export enum SalaryFit {
  NoJobSalary = 0,
  InRange = 1,
  Above = 2,
  Below = 3
}

// === QUERIES (READ) ===

/**
 * One application on the board
 * Corresponds to: BoardCardDto in GetJobBoardQueryDto.cs
 */
export interface BoardCardDto {
  applicationId: number;
  applicantName: string;
  cityName: string;
  desiredSalaryMin: number;
  desiredSalaryMax: number;
  desiredSalaryCurrencyCode: string;
  /** yyyy-MM-dd */
  availableFrom: string;
  appliedAtUtc: string;
}

/**
 * One column (pipeline stage)
 * Corresponds to: BoardColumnDto in GetJobBoardQueryDto.cs
 */
export interface BoardColumnDto {
  stageId: number;
  name: string;
  stageType: PipelineStageType;
  cards: BoardCardDto[];
}

/**
 * Response for GET /JobPosts/{jobPostId}/board (every member)
 * Corresponds to: GetJobBoardQueryDto.cs
 */
export interface GetJobBoardQueryDto {
  jobPostId: number;
  jobTitle: string;
  jobStatus: JobPostStatus;
  columns: BoardColumnDto[];
}

/**
 * Response for GET /Applications/{id} (every member)
 * Corresponds to: GetApplicationByIdQueryDto.cs
 */
export interface GetApplicationByIdQueryDto {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  phone: string;
  cityName: string;
  linkedInUrl: string | null;
  portfolioUrl: string | null;
  jobPostId: number | null;
  jobTitle: string | null;
  currentStageId: number | null;
  currentStageName: string | null;
  currentStageType: PipelineStageType | null;
  coverLetter: string;
  desiredSalaryMin: number;
  desiredSalaryMax: number;
  desiredSalaryCurrencyCode: string;
  /** yyyy-MM-dd */
  availableFrom: string;
  appliedAtUtc: string;
  /** Post's salary range (null ends are open) */
  jobSalaryMin: number | null;
  jobSalaryMax: number | null;
  jobSalaryCurrencyCode: string | null;
  /** Desired salary converted to the post's currency at today's rate */
  desiredSalaryMinInJobCurrency: number | null;
  desiredSalaryMaxInJobCurrency: number | null;
  salaryFit: SalaryFit;
  cvFileName: string;
  cvFileSizeBytes: number;
}

/**
 * One note in GET /Applications/{id}/notes
 * Corresponds to: ListApplicationNotesQueryDto.cs
 */
export interface ApplicationNoteDto {
  id: number;
  text: string;
  authorName: string;
  createdAtUtc: string;
  /** author or Owner */
  canDelete: boolean;
}

/**
 * Response for GET /Applications/{id}/ratings
 * Corresponds to: GetApplicationRatingsQueryDto.cs
 */
export interface ApplicationRatingsDto {
  /** one decimal; null when nobody rated yet */
  average: number | null;
  count: number;
  /** current member's score */
  myScore: number | null;
}

/**
 * One row of GET /Applications/{id}/history (oldest first)
 * Corresponds to: ListStageHistoryQueryDto.cs
 */
export interface StageHistoryDto {
  id: number;
  /** null for the first row: the applicant applied */
  fromStageName: string | null;
  fromStageType: PipelineStageType | null;
  toStageName: string;
  toStageType: PipelineStageType;
  /** null when no team member made the change */
  changedByName: string | null;
  changedAtUtc: string;
}

// === COMMANDS (WRITE) ===

/**
 * Response of POST /Applications/{id}/hire
 * Corresponds to: DecideApplicationCommandDto.cs
 */
export interface DecideApplicationCommandDto {
  /** True when this hire filled the last open position and the post was closed */
  jobPostClosed: boolean;
}

/** Body of PUT /Applications/{id}/stage */
export interface MoveApplicationCommand {
  stageId: number;
}
