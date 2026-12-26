using Market.Domain.Entities.Jobs;

namespace Market.Application.Modules.Applications.History.Queries.List;

/// <summary>Stage changes of an application in time order, oldest first (every member).</summary>
public sealed class ListStageHistoryQuery : IRequest<List<ListStageHistoryQueryDto>>
{
    public required int ApplicationId { get; init; }
}

public sealed class ListStageHistoryQueryDto
{
    public required int Id { get; init; }

    /// <summary>null for the first row (the applicant applied).</summary>
    public string? FromStageName { get; init; }
    public PipelineStageType? FromStageType { get; init; }

    public required string ToStageName { get; init; }
    public required PipelineStageType ToStageType { get; init; }

    /// <summary>null when no team member made the change.</summary>
    public string? ChangedByName { get; init; }
    public required DateTime ChangedAtUtc { get; init; }
}
