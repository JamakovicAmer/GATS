namespace Market.Application.Modules.Companies.Commands.Register;

/// <summary>
/// Registers a new company together with its owner account. The owner is logged in immediately
/// (the response contains tokens, same shape as login and register).
/// </summary>
public sealed class RegisterCompanyCommand : IRequest<RegisterCompanyCommandDto>
{
    // === Company ===

    public string CompanyName { get; init; } = string.Empty;

    /// <summary>Id from GET /Lookups (industries).</summary>
    public int IndustryId { get; init; }

    /// <summary>Approximate number of employees.</summary>
    public int EmployeeCount { get; init; }

    /// <summary>Id from GET /Lookups (cities).</summary>
    public int CityId { get; init; }

    public string CompanyAddress { get; init; } = string.Empty;

    /// <summary>Contact email of the company (shown on the profile, not used for login).</summary>
    public string CompanyEmail { get; init; } = string.Empty;

    /// <summary>(optional)</summary>
    public string? CompanyPhone { get; init; }

    /// <summary>Absolute http(s) address. (optional)</summary>
    public string? Website { get; init; }

    // === Owner account ===

    public string Firstname { get; init; } = string.Empty;

    public string Lastname { get; init; } = string.Empty;

    /// <summary>Login email of the owner; must not belong to another account.</summary>
    public string Email { get; init; } = string.Empty;

    /// <summary>At least 8 characters with at least one letter and one digit (see <see cref="PasswordRules"/>).</summary>
    public string Password { get; init; } = string.Empty;

    /// <summary>(optional)</summary>
    public string? Phone { get; init; }
}
