namespace Market.Application.Modules.Companies.Queries.GetCurrent;

public sealed class GetCurrentCompanyQueryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required string Slug { get; init; }
    public string? Description { get; init; }
    public string? Mission { get; init; }
    public string? Vision { get; init; }
    public required int IndustryId { get; init; }
    public required string IndustryName { get; init; }
    public required int EmployeeCount { get; init; }
    public int? FoundedYear { get; init; }
    public string? Website { get; init; }
    public required string Email { get; init; }
    public string? Phone { get; init; }
    public required string Address { get; init; }
    public required int CityId { get; init; }
    public required string CityName { get; init; }

    /// <summary>The current user's role in this company (from the database, not from the token).</summary>
    public required CompanyRole MyRole { get; init; }
}
