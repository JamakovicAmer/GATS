namespace Market.Application.Modules.Jobs.Public.Queries.GetByToken;

/// <summary>What a candidate sees. No internal data: no Ids of the company, no author, no hidden salary.</summary>
public sealed class GetPublicJobPostQueryDto
{
    public required Guid Token { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required string CityName { get; init; }
    public required string CountryCode { get; init; }
    public required string JobCategoryName { get; init; }
    public required string EmploymentTypeName { get; init; }
    public required string SeniorityLevelName { get; init; }
    public required string WorkModeName { get; init; }
    /// <summary>null when the company keeps the salary internal (IsSalaryPublic = false) or did not set it</summary>
    public decimal? SalaryMin { get; init; }
    public decimal? SalaryMax { get; init; }
    public string? SalaryCurrencyCode { get; init; }
    public bool? IsSalaryGross { get; init; }
    public required int OpenPositions { get; init; }
    public required DateTime ApplicationDeadlineUtc { get; init; }
    public required DateTime PublishedAtUtc { get; init; }
    public required PublicCompanyDto Company { get; init; }
}

public sealed class PublicCompanyDto
{
    public required string Name { get; init; }
    public required string Slug { get; init; }
    public string? Description { get; init; }
    public required string IndustryName { get; init; }
    public required string CityName { get; init; }
    public required int EmployeeCount { get; init; }
    public string? Website { get; init; }
    public string? LogoUrl { get; init; }
}
