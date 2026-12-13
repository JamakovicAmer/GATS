using Market.Application.Modules.Jobs.JobPosts.Common;

namespace Market.Application.Modules.Jobs.JobPosts.Commands.Update;

public sealed class UpdateJobPostCommandValidator : JobPostCommandValidator<UpdateJobPostCommand>
{
    public UpdateJobPostCommandValidator(TimeProvider timeProvider) : base(timeProvider)
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("Id mora biti pozitivan broj.");
    }
}
