namespace Market.Application.Modules.Jobs.JobPosts.Commands.ChangeStatus;

/// <summary>Publishes, closes or archives a job post (Owner or Recruiter).</summary>
public sealed class ChangeJobPostStatusCommand : IRequest
{
    public required int Id { get; init; }
    public required JobPostStatusAction Action { get; init; }
}
