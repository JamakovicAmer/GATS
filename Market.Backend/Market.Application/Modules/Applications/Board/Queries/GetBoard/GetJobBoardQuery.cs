namespace Market.Application.Modules.Applications.Board.Queries.GetBoard;

/// <summary>Kanban board of a job post: its stages in order, each with its applications (every member).</summary>
public sealed class GetJobBoardQuery : IRequest<GetJobBoardQueryDto>
{
    public required int JobPostId { get; init; }
}
