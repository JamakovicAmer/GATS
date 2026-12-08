namespace Market.Application.Abstractions;

/// <summary>
/// The company (tenant) the current request works in: the active company from the access token,
/// confirmed in the database. The token alone is not trusted for the role, because a member can be
/// removed, deactivated or get another role while the token is still valid.
/// </summary>
public interface ICurrentTenantService
{
    /// <summary>
    /// Active company Id from the access token ("company_id" claim). Not checked yet.
    /// </summary>
    int? CompanyId { get; }

    /// <summary>
    /// The current user's active membership in the active company, or null when there is no active company,
    /// the user is not an active member, or the company is inactive. Loaded once per request.
    /// </summary>
    Task<TenantMembership?> GetMembershipAsync(CancellationToken ct);

    /// <summary>
    /// Like <see cref="GetMembershipAsync"/>, but throws <see cref="Common.Exceptions.MarketForbiddenException"/> (403)
    /// when there is no membership or its role is not one of <paramref name="allowedRoles"/> (empty = any role).
    /// </summary>
    Task<TenantMembership> RequireMembershipAsync(CancellationToken ct, params CompanyRole[] allowedRoles);
}

/// <summary>
/// Confirmed membership of the current user in the active company.
/// </summary>
public sealed record TenantMembership(int CompanyId, int UserId, int MemberId, CompanyRole Role);
