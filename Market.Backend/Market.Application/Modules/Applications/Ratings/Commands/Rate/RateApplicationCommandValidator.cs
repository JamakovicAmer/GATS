using Market.Domain.Entities.Applications;

namespace Market.Application.Modules.Applications.Ratings.Commands.Rate;

public sealed class RateApplicationCommandValidator : AbstractValidator<RateApplicationCommand>
{
    public RateApplicationCommandValidator()
    {
        RuleFor(x => x.Score)
            .InclusiveBetween(ApplicationRatingEntity.Constraints.MinScore, ApplicationRatingEntity.Constraints.MaxScore)
            .WithMessage("Ocjena mora biti od 1 do 5.");
    }
}
