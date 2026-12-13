using Market.Application.Modules.Jobs.JobPosts.Common;

namespace Market.Application.Modules.Jobs.JobPosts.Commands.Update;

/// <summary>Updates a draft or published job post (Owner or Recruiter). Closed and archived posts cannot be changed.</summary>
public sealed class UpdateJobPostCommand : JobPostCommandBase, IRequest
{
    [JsonIgnore]
    public int Id { get; set; }
}
