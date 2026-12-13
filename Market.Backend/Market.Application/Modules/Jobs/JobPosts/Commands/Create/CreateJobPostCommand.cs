using Market.Application.Modules.Jobs.JobPosts.Common;

namespace Market.Application.Modules.Jobs.JobPosts.Commands.Create;

/// <summary>Creates a job post as a draft in the active company (Owner or Recruiter); returns the new Id.</summary>
public sealed class CreateJobPostCommand : JobPostCommandBase, IRequest<int>;
