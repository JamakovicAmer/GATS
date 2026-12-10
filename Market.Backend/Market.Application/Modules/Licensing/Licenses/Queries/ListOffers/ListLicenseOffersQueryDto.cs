namespace Market.Application.Modules.Licensing.Licenses.Queries.ListOffers;

public sealed class ListLicenseOffersQueryDto
{
    /// <summary>Currency of <see cref="LicenseOfferDto.Price"/> (upper case).</summary>
    public required string Currency { get; init; }

    /// <summary>Currencies the company can choose from.</summary>
    public required IReadOnlyList<string> PaymentCurrencies { get; init; }

    public required IReadOnlyList<LicenseOfferDto> Plans { get; init; }
}

public sealed class LicenseOfferDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    public required int DurationDays { get; init; }

    /// <summary>Null = unlimited.</summary>
    public int? MaxActiveJobPosts { get; init; }

    public required bool IsFree { get; init; }

    /// <summary>Price as defined on the plan, in its own currency (e.g. 50 EUR).</summary>
    public required decimal PlanPrice { get; init; }
    public required string PlanCurrency { get; init; }

    /// <summary>Price in the chosen currency, rounded to its decimal places.</summary>
    public required decimal Price { get; init; }

    /// <summary>Applied rate plan currency → chosen currency (1 when they are the same).</summary>
    public required decimal Rate { get; init; }

    /// <summary>Since when the applied rate is valid.</summary>
    public required DateTime RateDateUtc { get; init; }
}
