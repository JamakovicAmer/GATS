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

    /// <summary>
    /// Reference of a simulated payment: "SIM-" + date + 8 random hex characters.
    /// A real payment provider would return its own transaction id instead.
    /// </summary>
    public static string NewReference(string prefix, DateTime nowUtc) =>
        $"{prefix}-{nowUtc:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";

    /// <summary>
    /// Amount in KM: the plan price × the plan currency's rate to KM, rounded to 2 decimals
    /// (away from zero, like the currency converter). It is calculated from the plan price and not from the
    /// already rounded amount in the payment currency, so the value in KM is rounded only once.
    /// </summary>
    public static decimal ToBase(decimal planPrice, decimal planRateToBase) =>
        Math.Round(planPrice * planRateToBase, 2, MidpointRounding.AwayFromZero);
}
