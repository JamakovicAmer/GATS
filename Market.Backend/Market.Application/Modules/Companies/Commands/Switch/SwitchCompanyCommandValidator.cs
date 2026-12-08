namespace Market.Application.Modules.Companies.Commands.Switch;

public sealed class SwitchCompanyCommandValidator : AbstractValidator<SwitchCompanyCommand>
{
    public SwitchCompanyCommandValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("Firma je obavezna.");

        RuleFor(x => x.RefreshToken)
            .NotEmpty().WithMessage("Refresh token je obavezan.");
    }
}
