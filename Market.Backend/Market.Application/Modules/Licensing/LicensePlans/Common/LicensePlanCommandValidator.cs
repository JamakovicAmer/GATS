using Market.Domain.Entities.Licensing;

namespace Market.Application.Modules.Licensing.LicensePlans.Common;

/// <summary>
/// Rules of a plan that need no database. The handlers check that the currency exists,
/// that the name is free and that there is only one free plan.
/// </summary>
public abstract class LicensePlanCommandValidator<TCommand> : AbstractValidator<TCommand>
    where TCommand : LicensePlanCommandBase
{
    protected LicensePlanCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Naziv plana je obavezan.")
            .MaximumLength(LicensePlanEntity.Constraints.NameMaxLength)
            .WithMessage($"Naziv može imati najviše {LicensePlanEntity.Constraints.NameMaxLength} znakova.");

        RuleFor(x => x.Description)
            .MaximumLength(LicensePlanEntity.Constraints.DescriptionMaxLength)
            .WithMessage($"Opis može imati najviše {LicensePlanEntity.Constraints.DescriptionMaxLength} znakova.");

        // A free plan costs exactly 0, a paid plan more than 0
        RuleFor(x => x.Price)
            .Equal(0m).When(x => x.IsFree)
            .WithMessage("Besplatan plan mora imati cijenu 0.");

        RuleFor(x => x.Price)
            .GreaterThan(0m).When(x => !x.IsFree)
            .WithMessage("Cijena plaćenog plana mora biti veća od 0.");

        RuleFor(x => x.Price)
            .LessThanOrEqualTo(LicensePlanEntity.Constraints.MaxPrice)
            .WithMessage($"Cijena može biti najviše {LicensePlanEntity.Constraints.MaxPrice:0}.")
            .PrecisionScale(18, LicensePlanEntity.Constraints.PriceDecimals, ignoreTrailingZeros: true)
            .WithMessage($"Cijena može imati najviše {LicensePlanEntity.Constraints.PriceDecimals} decimale.");

        RuleFor(x => x.PriceCurrencyId)
            .GreaterThan(0).WithMessage("Valuta je obavezna.");

        RuleFor(x => x.DurationDays)
            .InclusiveBetween(LicensePlanEntity.Constraints.MinDurationDays, LicensePlanEntity.Constraints.MaxDurationDays)
            .WithMessage($"Trajanje mora biti između {LicensePlanEntity.Constraints.MinDurationDays} i {LicensePlanEntity.Constraints.MaxDurationDays} dana.");

        RuleFor(x => x.MaxActiveJobPosts)
            .InclusiveBetween(1, LicensePlanEntity.Constraints.MaxActiveJobPostsLimit)
            .When(x => x.MaxActiveJobPosts is not null)
            .WithMessage($"Broj oglasa mora biti između 1 i {LicensePlanEntity.Constraints.MaxActiveJobPostsLimit} (prazno = neograničeno).");

        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo(0).WithMessage("Redoslijed ne može biti negativan.");
    }
}
