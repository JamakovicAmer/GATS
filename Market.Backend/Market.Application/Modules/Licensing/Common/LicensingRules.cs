namespace Market.Application.Modules.Licensing.Common;

/// <summary>
/// Business rules of licensing that are shared by several handlers.
/// </summary>
public static class LicensingRules
{
    /// <summary>
    /// Currencies a company can pay a license in (KM, EUR, USD). The plan price stays in its own currency
    /// and is converted with the starter currency converter at the rate valid at the moment of payment.
    /// </summary>
    public static readonly IReadOnlyList<string> PaymentCurrencies = ["BAM", "EUR", "USD"];

    public static bool IsPaymentCurrency(string? code) =>
        code is not null && PaymentCurrencies.Contains(code.Trim().ToUpperInvariant());
}
