namespace Market.Application.Modules.Jobs.JobPosts.Commands.Delete;

/// <summary>Deletes a draft (Owner or Recruiter). A published post is closed instead, so its applications stay.</summary>
public sealed class DeleteJobPostCommand : IRequest
{
    public required int Id { get; init; }
}
