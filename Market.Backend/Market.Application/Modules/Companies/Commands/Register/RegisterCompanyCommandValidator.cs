using Market.Domain.Entities.Companies;

namespace Market.Application.Modules.Companies.Commands.Register;

/// <summary>
/// Checks only the request itself (no database access, see ValidationBehavior).
/// Whether the industry and the city exist and whether the email is free is checked by the handler.
/// Owner fields follow the same rules as <see cref="Auth.Commands.Register.RegisterCommandValidator"/>.
/// </summary>
public sealed class RegisterCompanyCommandValidator : AbstractValidator<RegisterCompanyCommand>
{
    public RegisterCompanyCommandValidator()
    {
        // === Company ===

        RuleFor(x => x.CompanyName)
            .NotEmpty().WithMessage("Naziv firme je obavezan.")
            .MaximumLength(CompanyEntity.Constraints.NameMaxLength)
            .WithMessage($"Naziv firme može imati najviše {CompanyEntity.Constraints.NameMaxLength} znakova.")
            // the slug is made from the name, so the name needs at least one letter or digit
            .Must(name => SlugGenerator.Generate(name, CompanyEntity.Constraints.SlugMaxLength).Length > 0)
            .WithMessage("Naziv firme mora sadržavati bar jedno slovo ili cifru.");

        RuleFor(x => x.IndustryId)
            .GreaterThan(0).WithMessage("Djelatnost je obavezna.");

        RuleFor(x => x.EmployeeCount)
            .InclusiveBetween(CompanyEntity.Constraints.MinEmployeeCount, CompanyEntity.Constraints.MaxEmployeeCount)
            .WithMessage($"Broj uposlenih mora biti između {CompanyEntity.Constraints.MinEmployeeCount} i {CompanyEntity.Constraints.MaxEmployeeCount}.");

        RuleFor(x => x.CityId)
            .GreaterThan(0).WithMessage("Grad je obavezan.");

        RuleFor(x => x.CompanyAddress)
            .NotEmpty().WithMessage("Adresa firme je obavezna.")
            .MaximumLength(CompanyEntity.Constraints.AddressMaxLength)
            .WithMessage($"Adresa može imati najviše {CompanyEntity.Constraints.AddressMaxLength} znakova.");

        RuleFor(x => x.CompanyEmail)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Email firme je obavezan.")
            .MaximumLength(CompanyEntity.Constraints.EmailMaxLength)
            .WithMessage($"Email može imati najviše {CompanyEntity.Constraints.EmailMaxLength} znakova.")
            .EmailAddress().WithMessage("Email nije ispravan.");

        RuleFor(x => x.CompanyPhone)
            .ValidOptionalPhone();

        RuleFor(x => x.Website)
            .ValidOptionalHttpUrl(CompanyEntity.Constraints.WebsiteMaxLength);

        // === Owner account ===

        RuleFor(x => x.Firstname)
            .NotEmpty().WithMessage("Ime je obavezno.")
            .MaximumLength(MarketUserEntity.Constraints.FirstnameMaxLength)
            .WithMessage($"Ime može imati najviše {MarketUserEntity.Constraints.FirstnameMaxLength} znakova.");

        RuleFor(x => x.Lastname)
            .NotEmpty().WithMessage("Prezime je obavezno.")
            .MaximumLength(MarketUserEntity.Constraints.LastnameMaxLength)
            .WithMessage($"Prezime može imati najviše {MarketUserEntity.Constraints.LastnameMaxLength} znakova.");

        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Email je obavezan.")
            .MaximumLength(MarketUserEntity.Constraints.EmailMaxLength)
            .WithMessage($"Email može imati najviše {MarketUserEntity.Constraints.EmailMaxLength} znakova.")
            .EmailAddress().WithMessage("Email nije ispravan.");

        RuleFor(x => x.Password)
            .ValidPassword();

        RuleFor(x => x.Phone)
            .ValidOptionalPhone();
    }
}
