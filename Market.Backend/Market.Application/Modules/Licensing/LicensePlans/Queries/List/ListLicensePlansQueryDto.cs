namespace Market.Application.Modules.Licensing.LicensePlans.Queries.List;

public sealed class ListLicensePlansQueryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required decimal Price { get; init; }
    public required string PriceCurrencyCode { get; init; }
    public required int DurationDays { get; init; }

    /// <summary>Null = unlimited.</summary>
    public int? MaxActiveJobPosts { get; init; }

    public required bool IsFree { get; init; }
    public required bool IsActive { get; init; }
    public required int SortOrder { get; init; }
}
