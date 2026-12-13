using Market.Domain.Entities.Licensing;

namespace Market.Application.Modules.Licensing.Licenses.Queries.ListPayments;

public sealed class ListPaymentTransactionsQueryDto
{
    public required int Id { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public required PaymentTransactionType Type { get; init; }
    public required string Reference { get; init; }
    public required string PlanName { get; init; }

    /// <summary>Amount in <see cref="Currency"/>, always positive.</summary>
    public required decimal Amount { get; init; }
    public required string Currency { get; init; }

    /// <summary>Applied rate plan currency → payment currency.</summary>
    public required decimal ExchangeRate { get; init; }

    /// <summary>Rate of the payment currency to KM.</summary>
    public required decimal RateToBase { get; init; }

    public required decimal AmountInBase { get; init; }

    /// <summary>For a refund: reference of the returned payment.</summary>
    public string? RelatedReference { get; init; }

    public required string CreatedBy { get; init; }
}
