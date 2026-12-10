using Market.Application.Modules.Licensing.Common;

namespace Market.Application.Modules.Licensing.Licenses.Commands.Purchase;

public sealed class PurchaseLicenseCommandValidator : AbstractValidator<PurchaseLicenseCommand>
{
    public PurchaseLicenseCommandValidator()
    {
        RuleFor(x => x.LicensePlanId)
            .GreaterThan(0).WithMessage("Plan je obavezan.");

        RuleFor(x => x.Currency)
            .Must(LicensingRules.IsPaymentCurrency)
            .WithMessage($"Licencu je moguće platiti samo u valutama: {string.Join(", ", LicensingRules.PaymentCurrencies)}.");

        RuleFor(x => x.ExpectedAmount)
            .GreaterThan(0).WithMessage("Iznos mora biti veći od 0.");
    }
}
