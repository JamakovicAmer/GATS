namespace Market.Application.Modules.Jobs.Public.Queries.Search;

/// <summary>One card in the public job search. The salary is sent only when the company made it public.</summary>
public sealed class SearchPublicJobPostsQueryDto
{
    public required Guid Token { get; init; }
    public required string Title { get; init; }
    public required string CompanyName { get; init; }
    public string? CompanyLogoUrl { get; init; }
    public required string CityName { get; init; }
    public required string EmploymentTypeName { get; init; }
    public required string WorkModeName { get; init; }
    public required string SeniorityLevelName { get; init; }
    public decimal? SalaryMin { get; init; }
    public decimal? SalaryMax { get; init; }
    public string? SalaryCurrencyCode { get; init; }
    public required DateTime ApplicationDeadlineUtc { get; init; }
    public required DateTime PublishedAtUtc { get; init; }
}
