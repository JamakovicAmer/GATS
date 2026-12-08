using Market.Domain.Common;
using Market.Domain.Entities.Finance;

namespace Market.Domain.Entities.Licensing;

/// <summary>
/// A plan that a company buys to publish job posts (Free, Basic, Pro, Unlimited...).
/// The price is stored in its own currency (EUR for the seeded plans); a company can pay in another
/// currency, converted at the moment of payment.
/// </summary>
public class LicensePlanEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    /// <summary>Price for one period (<see cref="DurationDays"/>), in <see cref="PriceCurrency"/>.</summary>
    public decimal Price { get; set; }

    public int PriceCurrencyId { get; set; }
    public CurrencyEntity? PriceCurrency { get; set; }

    /// <summary>How long a bought license lasts, e.g. 30 days.</summary>
    public int DurationDays { get; set; }

    /// <summary>
    /// How many job posts may be published at the same time. Null = unlimited.
    /// </summary>
    public int? MaxActiveJobPosts { get; set; }

    /// <summary>
    /// A free plan costs nothing and each company can activate it only once (trial).
    /// </summary>
    public bool IsFree { get; set; }

    /// <summary>Only active plans can be bought; existing licenses of an inactive plan stay valid.</summary>
    public bool IsActive { get; set; }

    /// <summary>Order on the plans page (smaller first).</summary>
    public int SortOrder { get; set; }

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int NameMaxLength = 50;
        public const int DescriptionMaxLength = 500;
        public const decimal MaxPrice = 100_000m;
        public const int PriceDecimals = 2;
        public const int MinDurationDays = 1;
        public const int MaxDurationDays = 366;
        public const int MaxActiveJobPostsLimit = 10_000;
    }
}
