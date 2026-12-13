using Market.Domain.Entities.Licensing;

namespace Market.Application.Modules.Licensing.Licenses.Queries.ListPayments;

/// <summary>
/// Payments and refunds of the active company, newest first (company owner only).
/// </summary>
public sealed class ListPaymentTransactionsQuery : BasePagedQuery<ListPaymentTransactionsQueryDto>
{
    /// <summary>Search by reference or plan name (contains). (optional)</summary>
    public string? Search { get; init; }

    /// <summary>Only payments or only refunds. (optional)</summary>
    public PaymentTransactionType? Type { get; init; }

    /// <summary>Only transactions in this currency, e.g. "EUR". (optional)</summary>
    public string? Currency { get; init; }

    /// <summary>From this day (inclusive, UTC date). (optional)</summary>
    public DateTime? FromUtc { get; init; }

    /// <summary>Up to and including this day (UTC date). (optional)</summary>
    public DateTime? ToUtc { get; init; }
}
