using Market.Domain.Entities.Jobs;

namespace Market.Application.Modules.Applications.Board.Queries.GetBoard;

public sealed class GetJobBoardQueryDto
{
    public required int JobPostId { get; init; }
    public required string JobTitle { get; init; }
    public required JobPostStatus JobStatus { get; init; }
    public required List<BoardColumnDto> Columns { get; init; }
}

public sealed class BoardColumnDto
{
    public required int StageId { get; init; }
    public required string Name { get; init; }
    public required PipelineStageType StageType { get; init; }
    public required List<BoardCardDto> Cards { get; init; }
}

/// <summary>One application on the board (short data; the detail page shows the rest).</summary>
public sealed class BoardCardDto
{
    public required int ApplicationId { get; init; }
    public required string ApplicantName { get; init; }
    public required string CityName { get; init; }
    public required decimal DesiredSalaryMin { get; init; }
    public required decimal DesiredSalaryMax { get; init; }
    public required string DesiredSalaryCurrencyCode { get; init; }
    public required DateOnly AvailableFrom { get; init; }
    public required DateTime AppliedAtUtc { get; init; }
}
