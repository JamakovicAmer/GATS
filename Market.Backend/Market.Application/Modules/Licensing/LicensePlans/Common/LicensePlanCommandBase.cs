namespace Market.Application.Modules.Licensing.LicensePlans.Common;

/// <summary>
/// Fields shared by creating and updating a license plan (one validator for both).
/// </summary>
public abstract class LicensePlanCommandBase
{
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public decimal Price { get; init; }
    public int PriceCurrencyId { get; init; }
    public int DurationDays { get; init; }

    /// <summary>Null = unlimited number of published job posts.</summary>
    public int? MaxActiveJobPosts { get; init; }

    public bool IsFree { get; init; }
    public bool IsActive { get; init; }
    public int SortOrder { get; init; }
}
