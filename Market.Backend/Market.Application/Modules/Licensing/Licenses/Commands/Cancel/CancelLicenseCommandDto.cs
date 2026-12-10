namespace Market.Application.Modules.Licensing.Licenses.Commands.Cancel;

public sealed class CancelLicenseCommandDto
{
    public required int LicenseId { get; init; }
    public required int UnusedDays { get; init; }

    /// <summary>Refunded amount (0 when nothing was paid or no whole day was left).</summary>
    public required decimal RefundAmount { get; init; }

    public string? Currency { get; init; }

    /// <summary>Reference of the refund transaction; null when there was no refund.</summary>
    public string? RefundReference { get; init; }
}
