namespace Market.Application.Modules.Companies.Settings.Commands.Update;

public sealed class UpdateCompanySettingsCommandValidator : AbstractValidator<UpdateCompanySettingsCommand>
{
    public UpdateCompanySettingsCommandValidator()
    {
        RuleFor(x => x.DefaultCurrencyId).GreaterThan(0).WithMessage("Zadana valuta je obavezna.");

        RuleFor(x => x.ApplicationReceivedEmailTemplate).Template();
        RuleFor(x => x.HiredEmailTemplate).Template();
        RuleFor(x => x.RejectedEmailTemplate).Template();
    }
}

internal static class TemplateRules
{
    public static IRuleBuilderOptions<T, string> Template<T>(this IRuleBuilder<T, string> rule) => rule
        .Must(t => !string.IsNullOrWhiteSpace(t)).WithMessage("Šablon emaila je obavezan.")
        .MaximumLength(CompanySettingsEntity.Constraints.EmailTemplateMaxLength)
        .WithMessage($"Šablon može imati najviše {CompanySettingsEntity.Constraints.EmailTemplateMaxLength} znakova.");
}
