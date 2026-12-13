using Market.Domain.Entities.Jobs;

namespace Market.Application.Modules.Jobs.PipelineStages.Queries.List;

public sealed class ListPipelineStagesQueryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required int SortOrder { get; init; }
    public required PipelineStageType StageType { get; init; }
    public required bool IsSystem { get; init; }
}
