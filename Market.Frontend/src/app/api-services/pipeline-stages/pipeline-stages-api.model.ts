/**
 * Corresponds to: PipelineStageType.cs (sent and received as a number)
 */
export enum PipelineStageType {
  Custom = 1,
  Applied = 2,
  Hired = 3,
  Rejected = 4
}

// === QUERIES (READ) ===

/**
 * Response item for GET /JobPosts/{jobPostId}/stages (in board order)
 * Corresponds to: ListPipelineStagesQueryDto.cs
 */
export interface ListPipelineStagesQueryDto {
  id: number;
  /** system stages have an English name; the UI shows a translation by stageType */
  name: string;
  sortOrder: number;
  stageType: PipelineStageType;
  isSystem: boolean;
}

// === COMMANDS (WRITE) ===

/** Body of POST /JobPosts/{jobPostId}/stages and PUT /JobPosts/{jobPostId}/stages/{id} */
export interface PipelineStageNameCommand {
  name: string;
}

/** Body of PUT /JobPosts/{jobPostId}/stages/order: every custom stage exactly once */
export interface ReorderPipelineStagesCommand {
  stageIds: number[];
}
