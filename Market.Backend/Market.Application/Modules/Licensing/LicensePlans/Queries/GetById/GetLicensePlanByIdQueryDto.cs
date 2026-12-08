namespace Market.Application.Modules.Licensing.LicensePlans.Queries.GetById;

public sealed class GetLicensePlanByIdQueryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    public required decimal Price { get; init; }
    public required int PriceCurrencyId { get; init; }
    public required string PriceCurrencyCode { get; init; }
    public required int DurationDays { get; init; }
    public int? MaxActiveJobPosts { get; init; }
    public required bool IsFree { get; init; }
    public required bool IsActive { get; init; }
    public required int SortOrder { get; init; }
}
