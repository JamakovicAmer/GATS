namespace Market.Application.Modules.Companies.Commands.UpdateCurrent;

/// <summary>
/// Same rules for the shared fields as <see cref="Register.RegisterCompanyCommandValidator"/>.
/// Whether the industry and the city exist is checked by the handler.
/// </summary>
public sealed class UpdateCurrentCompanyCommandValidator : AbstractValidator<UpdateCurrentCompanyCommand>
{
    public UpdateCurrentCompanyCommandValidator(TimeProvider timeProvider)
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Naziv firme je obavezan.")
            .MaximumLength(CompanyEntity.Constraints.NameMaxLength)
            .WithMessage($"Naziv firme može imati najviše {CompanyEntity.Constraints.NameMaxLength} znakova.");

        RuleFor(x => x.IndustryId)
            .GreaterThan(0).WithMessage("Djelatnost je obavezna.");

        RuleFor(x => x.EmployeeCount)
            .InclusiveBetween(CompanyEntity.Constraints.MinEmployeeCount, CompanyEntity.Constraints.MaxEmployeeCount)
            .WithMessage($"Broj uposlenih mora biti između {CompanyEntity.Constraints.MinEmployeeCount} i {CompanyEntity.Constraints.MaxEmployeeCount}.");

        // A company cannot be founded in the future
        RuleFor(x => x.FoundedYear)
            .Must(year => year is null
                          || (year >= CompanyEntity.Constraints.MinFoundedYear
                              && year <= timeProvider.GetUtcNow().Year))
            .WithMessage($"Godina osnivanja mora biti između {CompanyEntity.Constraints.MinFoundedYear} i tekuće godine.");

        RuleFor(x => x.CityId)
            .GreaterThan(0).WithMessage("Grad je obavezan.");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Adresa firme je obavezna.")
            .MaximumLength(CompanyEntity.Constraints.AddressMaxLength)
            .WithMessage($"Adresa može imati najviše {CompanyEntity.Constraints.AddressMaxLength} znakova.");

        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Email firme je obavezan.")
            .MaximumLength(CompanyEntity.Constraints.EmailMaxLength)
            .WithMessage($"Email može imati najviše {CompanyEntity.Constraints.EmailMaxLength} znakova.")
            .EmailAddress().WithMessage("Email nije ispravan.");

        RuleFor(x => x.Phone)
            .ValidOptionalPhone();

        RuleFor(x => x.Website)
            .ValidOptionalHttpUrl(CompanyEntity.Constraints.WebsiteMaxLength);

        RuleFor(x => x.Description)
            .MaximumLength(CompanyEntity.Constraints.DescriptionMaxLength)
            .WithMessage($"Opis može imati najviše {CompanyEntity.Constraints.DescriptionMaxLength} znakova.");

        RuleFor(x => x.Mission)
            .MaximumLength(CompanyEntity.Constraints.MissionMaxLength)
            .WithMessage($"Misija može imati najviše {CompanyEntity.Constraints.MissionMaxLength} znakova.");

        RuleFor(x => x.Vision)
            .MaximumLength(CompanyEntity.Constraints.VisionMaxLength)
            .WithMessage($"Vizija može imati najviše {CompanyEntity.Constraints.VisionMaxLength} znakova.");
    }
}
