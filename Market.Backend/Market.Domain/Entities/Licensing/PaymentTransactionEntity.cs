using Market.Domain.Common;
using Market.Domain.Entities.Companies;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Licensing;

/// <summary>
/// A (simulated) payment for a license or a refund. Every transaction keeps the currency and amount
/// that was paid, the rates that were applied and the amount in the base currency (KM), so reports
/// and refunds never depend on today's exchange rates.
/// </summary>
public class PaymentTransactionEntity : BaseEntity, ITenantEntity
{
    public int CompanyId { get; set; }
    public CompanyEntity? Company { get; set; }

    public int CompanyLicenseId { get; set; }
    public CompanyLicenseEntity? CompanyLicense { get; set; }

    public PaymentTransactionType Type { get; set; }

    /// <summary>Currency of <see cref="Amount"/> (the currency the company paid in).</summary>
    public int CurrencyId { get; set; }
    public CurrencyEntity? Currency { get; set; }

    /// <summary>Amount in <see cref="Currency"/>, always positive (the type says whether it is a payment or a refund).</summary>
    public decimal Amount { get; set; }

    /// <summary>Applied rate plan currency → payment currency (1 when they are the same).</summary>
    public decimal ExchangeRate { get; set; }

    /// <summary>Rate of the payment currency to KM at the moment of the transaction (1 for KM).</summary>
    public decimal RateToBase { get; set; }

    /// <summary>Since when the applied rates were valid.</summary>
    public DateTime RateDateUtc { get; set; }

    /// <summary>The same amount in KM (base currency), for reports.</summary>
    public decimal AmountInBase { get; set; }

    /// <summary>Reference of the simulated payment, e.g. "SIM-20261206-1A2B3C4D".</summary>
    public string Reference { get; set; } = string.Empty;

    /// <summary>For a refund: the payment that is (partly) returned. Null for a payment.</summary>
    public int? RelatedTransactionId { get; set; }
    public PaymentTransactionEntity? RelatedTransaction { get; set; }

    /// <summary>Company member who made the transaction.</summary>
    public int CreatedByUserId { get; set; }
    public MarketUserEntity? CreatedByUser { get; set; }

    public static class Constraints
    {
        public const int ReferenceMaxLength = 40;
    }
}
