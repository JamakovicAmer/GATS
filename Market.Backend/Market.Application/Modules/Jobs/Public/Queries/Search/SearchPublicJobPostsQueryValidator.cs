using Market.Domain.Entities.Jobs;

namespace Market.Application.Modules.Jobs.Public.Queries.Search;

public sealed class SearchPublicJobPostsQueryValidator : AbstractValidator<SearchPublicJobPostsQuery>
{
    public const int MaxTextLength = 100;

    public SearchPublicJobPostsQueryValidator()
    {
        RuleFor(x => x.Search)
            .MaximumLength(MaxTextLength).WithMessage($"Pretraga može imati najviše {MaxTextLength} znakova.");

        RuleFor(x => x.Company)
            .MaximumLength(MaxTextLength).WithMessage($"Naziv firme može imati najviše {MaxTextLength} znakova.");

        RuleFor(x => x.MinSalary)
            .InclusiveBetween(0m, JobPostEntity.Constraints.MaxSalary)
            .When(x => x.MinSalary is not null)
            .WithMessage($"Plata mora biti između 0 i {JobPostEntity.Constraints.MaxSalary:0}.");
    }
}
