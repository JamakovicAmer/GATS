namespace Market.Application.Modules.Companies.Commands.Register;

/// <summary>
/// Tokens of the new owner plus the new company. The token part has the same shape as the login response,
/// so the client logs the owner in the same way.
/// </summary>
public sealed class RegisterCompanyCommandDto
{
    public required string AccessToken { get; init; }

    public required string RefreshToken { get; init; }

    public required DateTime AccessTokenExpiresAtUtc { get; init; }

    public required DateTime RefreshTokenExpiresAtUtc { get; init; }

    public required int CompanyId { get; init; }

    /// <summary>Generated from the company name, e.g. "celik-d-o-o".</summary>
    public required string CompanySlug { get; init; }
}
