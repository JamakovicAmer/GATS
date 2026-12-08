namespace Market.Application.Modules.Companies.Commands.UpdateCurrent;

/// <summary>
/// Updates the data of the active company (Owner only). The slug does not change with the name,
/// so public links stay valid.
/// </summary>
public sealed class UpdateCurrentCompanyCommand : IRequest
{
    public string Name { get; init; } = string.Empty;
    public int IndustryId { get; init; }
    public int EmployeeCount { get; init; }
    public int? FoundedYear { get; init; }
    public int CityId { get; init; }
    public string Address { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string? Phone { get; init; }
    public string? Website { get; init; }
    public string? Description { get; init; }
    public string? Mission { get; init; }
    public string? Vision { get; init; }
}
