using Market.Application.Modules.Jobs.JobPosts.Common;

namespace Market.Application.Modules.Jobs.JobPosts.Commands.Create;

public sealed class CreateJobPostCommandValidator(TimeProvider timeProvider)
    : JobPostCommandValidator<CreateJobPostCommand>(timeProvider);
