namespace Market.Application.Modules.Licensing.Licenses.Commands.Purchase;

public sealed class PurchaseLicenseCommandDto
{
    public required int LicenseId { get; init; }
    public required int TransactionId { get; init; }
    public required string Reference { get; init; }
    public required decimal Amount { get; init; }
    public required string Currency { get; init; }
    public required DateTime EndsAtUtc { get; init; }
}
