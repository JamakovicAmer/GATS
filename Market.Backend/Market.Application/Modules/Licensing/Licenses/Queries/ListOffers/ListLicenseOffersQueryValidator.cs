using Market.Application.Modules.Licensing.Common;

namespace Market.Application.Modules.Licensing.Licenses.Queries.ListOffers;

public sealed class ListLicenseOffersQueryValidator : AbstractValidator<ListLicenseOffersQuery>
{
    public ListLicenseOffersQueryValidator()
    {
        RuleFor(x => x.Currency)
            .Must(LicensingRules.IsPaymentCurrency)
            .WithMessage($"Licencu je moguće platiti samo u valutama: {string.Join(", ", LicensingRules.PaymentCurrencies)}.");
    }
}
