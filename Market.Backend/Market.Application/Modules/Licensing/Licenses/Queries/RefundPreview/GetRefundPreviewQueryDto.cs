namespace Market.Application.Modules.Licensing.Licenses.Queries.RefundPreview;

public sealed class GetRefundPreviewQueryDto
{
    public required int LicenseId { get; init; }
    public required string PlanName { get; init; }
    public required bool IsFree { get; init; }
    public required int TotalDays { get; init; }
    public required int UnusedDays { get; init; }

    /// <summary>What was paid (0 for a free license).</summary>
    public required decimal PaidAmount { get; init; }

    /// <summary>Refund in the currency of the payment (0 for a free license).</summary>
    public required decimal RefundAmount { get; init; }

    /// <summary>Currency of the payment and the refund; null for a free license.</summary>
    public string? Currency { get; init; }
}
