namespace Market.Application.Modules.Auth.Common;

/// <summary>
/// Session steps shared by the auth handlers. A "session" is one refresh token (one logged-in device/browser).
/// Neither method saves: the handler calls <c>SaveChangesAsync</c> once, together with its other changes.
/// </summary>
public static class UserSessionExtensions
{
    /// <summary>
    /// Issues a new access/refresh token pair for <paramref name="user"/> and adds the refresh token
    /// (its HASH only) to the context. Used by login, refresh, register, change password and company switch.
    /// The user must already have an Id (a new user is saved first), because the access token contains it.
    /// <para>
    /// The token is issued for the user's active company (see <see cref="ResolveActiveCompanyAsync"/>),
    /// and <c>ActiveCompanyId</c> is updated on the tracked user, so the handler's SaveChanges stores it.
    /// </para>
    /// </summary>
    public static async Task<JwtTokenPair> StartSessionAsync(
        this IAppDbContext ctx,
        IJwtTokenService jwt,
        MarketUserEntity user,
        CancellationToken ct,
        string? fingerprint = null)
    {
        var activeCompany = await ctx.ResolveActiveCompanyAsync(user, ct);
        user.ActiveCompanyId = activeCompany?.CompanyId;

        var tokens = jwt.IssueTokens(user, activeCompany);

        ctx.RefreshTokens.Add(new RefreshTokenEntity
        {
            TokenHash = tokens.RefreshTokenHash,
            ExpiresAtUtc = tokens.RefreshTokenExpiresAtUtc,
            UserId = user.Id,
            Fingerprint = fingerprint
        });

        return tokens;
    }

    /// <summary>
    /// The company the token is issued for: the remembered <c>ActiveCompanyId</c> if the user is still an active member
    /// of that active company, otherwise the company the user joined first. Null for users without a company.
    /// </summary>
    public static async Task<ActiveCompanyInfo?> ResolveActiveCompanyAsync(
        this IAppDbContext ctx,
        MarketUserEntity user,
        CancellationToken ct)
    {
        // The user's memberships in all companies, so the tenant filter is switched off
        var memberships = await ctx.CompanyMembers
            .IgnoreQueryFilters([QueryFilters.Tenant])
            .AsNoTracking()
            .Where(m => m.UserId == user.Id && m.IsActive && m.Company!.IsActive)
            .OrderBy(m => m.JoinedAtUtc)
            .ThenBy(m => m.CompanyId)
            .Select(m => new ActiveCompanyInfo(m.CompanyId, m.Role))
            .ToListAsync(ct);

        return memberships.FirstOrDefault(m => m.CompanyId == user.ActiveCompanyId)
            ?? memberships.FirstOrDefault();
    }

    /// <summary>
    /// Logs the user out everywhere: every active refresh token is revoked, and <c>TokenVersion</c> is incremented,
    /// so already issued access tokens are rejected too (the "ver" claim is checked on every request,
    /// see Market.API DependencyInjection). Used by password change/reset and by refresh token reuse detection.
    /// <para>
    /// The tokens are also deleted (soft delete), not only revoked. RefreshTokenCommandHandler treats a REVOKED token
    /// that comes back as stolen and closes all sessions again. After a password change, the user's other devices still
    /// have their old tokens and will try them: they must simply get 401, and must not close the new session
    /// of the device on which the password was changed.
    /// </para>
    /// </summary>
    public static async Task RevokeAllSessionsAsync(
        this IAppDbContext ctx,
        MarketUserEntity user,
        DateTime nowUtc,
        CancellationToken ct)
    {
        var activeTokens = await ctx.RefreshTokens
            .Where(x => x.UserId == user.Id && !x.IsRevoked)
            .ToListAsync(ct);

        foreach (var token in activeTokens)
        {
            token.IsRevoked = true;
            token.RevokedAtUtc = nowUtc;
        }

        ctx.RefreshTokens.RemoveRange(activeTokens);

        user.TokenVersion++;
    }
}
