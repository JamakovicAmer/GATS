import { JobPostStatus } from '../job-posts/job-posts-api.model';
import { PipelineStageType } from '../pipeline-stages/pipeline-stages-api.model';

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

// === COMMANDS (WRITE) ===

/** Body of PUT /Applications/{id}/stage */
export interface MoveApplicationCommand {
  stageId: number;
}
