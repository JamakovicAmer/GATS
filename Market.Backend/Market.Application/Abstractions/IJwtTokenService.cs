namespace Market.Application.Abstractions;

public sealed class JwtTokenPair
{
    public required string AccessToken { get; init; }
    public DateTime AccessTokenExpiresAtUtc { get; init; }

    public required string RefreshTokenRaw { get; init; }
    public required string RefreshTokenHash { get; init; }
    public DateTime RefreshTokenExpiresAtUtc { get; init; }
}

/// <summary>
/// The company the access token is issued for and the user's role in it at that moment.
/// Only informs the client (menus, routes); the API checks the membership in the database on every request.
/// </summary>
public sealed record ActiveCompanyInfo(int CompanyId, CompanyRole Role);

public interface IJwtTokenService
{
    /// <summary>
    /// Issues an access token and returns all its technical details.
    /// <paramref name="activeCompany"/> adds the "company_id" and "company_role" claims.
    /// </summary>
    JwtTokenPair IssueTokens(MarketUserEntity user, ActiveCompanyInfo? activeCompany = null);

    /// <summary>Hashes the refresh token for storage in the database.</summary>
    string HashRefreshToken(string rawToken);
}