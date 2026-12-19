using Market.Domain.Entities.Applications;

namespace Market.Application.Modules.Applications.Public.Commands.Submit;

/// <summary>
/// Rules that need no database. The handler checks the job post, city and currency, the duplicate application
/// and the content of the CV (that it really is a PDF).
/// </summary>
public sealed class SubmitApplicationCommandValidator : AbstractValidator<SubmitApplicationCommand>
{
    public SubmitApplicationCommandValidator(TimeProvider timeProvider)
    {
        const int nameMax = ApplicantEntity.Constraints.NameMaxLength;
        const decimal maxSalary = ApplicationEntity.Constraints.MaxSalary;

        RuleFor(x => x.FirstName)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("Ime je obavezno.")
            .MaximumLength(nameMax).WithMessage($"Ime može imati najviše {nameMax} znakova.");

        RuleFor(x => x.LastName)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("Prezime je obavezno.")
            .MaximumLength(nameMax).WithMessage($"Prezime može imati najviše {nameMax} znakova.");

        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Email je obavezan.")
            .MaximumLength(ApplicantEntity.Constraints.EmailMaxLength)
            .WithMessage($"Email može imati najviše {ApplicantEntity.Constraints.EmailMaxLength} znakova.")
            .EmailAddress().WithMessage("Email nije ispravan.");

        RuleFor(x => x.Phone)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("Telefon je obavezan.");
        RuleFor(x => (string?)x.Phone).ValidOptionalPhone().OverridePropertyName(nameof(SubmitApplicationCommand.Phone));

        RuleFor(x => x.CityId).GreaterThan(0).WithMessage("Grad je obavezan.");

        RuleFor(x => x.LinkedInUrl).ValidOptionalHttpUrl(ApplicantEntity.Constraints.UrlMaxLength);
        RuleFor(x => x.PortfolioUrl).ValidOptionalHttpUrl(ApplicantEntity.Constraints.UrlMaxLength);

        RuleFor(x => x.CoverLetter)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("Propratno pismo je obavezno.")
            .MaximumLength(ApplicationEntity.Constraints.CoverLetterMaxLength)
            .WithMessage($"Propratno pismo može imati najviše {ApplicationEntity.Constraints.CoverLetterMaxLength} znakova.");

        RuleFor(x => x.DesiredSalaryMin)
            .InclusiveBetween(1m, maxSalary).WithMessage($"Plata mora biti između 1 i {maxSalary:0}.")
            .PrecisionScale(18, ApplicationEntity.Constraints.SalaryDecimals, ignoreTrailingZeros: true)
            .WithMessage($"Plata može imati najviše {ApplicationEntity.Constraints.SalaryDecimals} decimale.");

        RuleFor(x => x.DesiredSalaryMax)
            .InclusiveBetween(1m, maxSalary).WithMessage($"Plata mora biti između 1 i {maxSalary:0}.")
            .PrecisionScale(18, ApplicationEntity.Constraints.SalaryDecimals, ignoreTrailingZeros: true)
            .WithMessage($"Plata može imati najviše {ApplicationEntity.Constraints.SalaryDecimals} decimale.")
            .GreaterThanOrEqualTo(x => x.DesiredSalaryMin).WithMessage("Iznos \"do\" ne može biti manji od iznosa \"od\".");

        RuleFor(x => x.DesiredSalaryCurrencyId).GreaterThan(0).WithMessage("Valuta je obavezna.");

        RuleFor(x => x.AvailableFrom)
            .Must(date =>
            {
                var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
                return date >= today && date <= today.AddDays(ApplicationEntity.Constraints.MaxAvailableFromDays);
            })
            .WithMessage($"Datum početka mora biti od danas do {ApplicationEntity.Constraints.MaxAvailableFromDays} dana unaprijed.");

        RuleFor(x => x.GdprConsent)
            .Equal(true).WithMessage("Za prijavu je potrebna saglasnost za obradu ličnih podataka.");

        RuleFor(x => x.Cv)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("CV je obavezan.")
            .Must(cv => cv!.Length > 0).WithMessage("CV fajl je prazan.")
            .Must(cv => cv!.Length <= ApplicationEntity.Constraints.MaxCvSizeBytes)
            .WithMessage($"CV može imati najviše {ApplicationEntity.Constraints.MaxCvSizeBytes / 1024 / 1024} MB.")
            .Must(cv => cv!.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            .WithMessage("CV mora biti PDF fajl.");
    }
}
