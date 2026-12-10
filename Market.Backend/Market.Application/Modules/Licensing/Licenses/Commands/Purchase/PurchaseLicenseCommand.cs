namespace Market.Application.Modules.Licensing.Licenses.Commands.Purchase;

/// <summary>
/// Buys a paid plan for the active company with a simulated payment (company owner only).
/// </summary>
public sealed class PurchaseLicenseCommand : IRequest<PurchaseLicenseCommandDto>
{
    public int LicensePlanId { get; init; }

    /// <summary>Payment currency: BAM, EUR or USD.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>
    /// The amount the owner saw and confirmed. If the price in the payment currency is different now
    /// (the plan or the rate changed meanwhile), nothing is charged and the API returns 409.
    /// </summary>
    public decimal ExpectedAmount { get; init; }
}
