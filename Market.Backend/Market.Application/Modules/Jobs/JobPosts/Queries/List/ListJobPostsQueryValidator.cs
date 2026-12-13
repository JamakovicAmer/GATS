namespace Market.Application.Modules.Jobs.JobPosts.Queries.List;

public sealed class ListJobPostsQueryValidator : AbstractValidator<ListJobPostsQuery>
{
    public ListJobPostsQueryValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum().When(x => x.Status is not null)
            .WithMessage("Nepoznat status oglasa.");
    }
}
