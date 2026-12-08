namespace Market.Application.Modules.Companies.Queries.GetMy;

public sealed class GetMyCompaniesQueryDto
{
    public required int CompanyId { get; init; }
    public required string Name { get; init; }
    public required string Slug { get; init; }
    public required CompanyRole Role { get; init; }

    /// <summary>True for the company the current access token is issued for.</summary>
    public required bool IsActive { get; init; }
}
