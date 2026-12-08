using Market.Application.Abstractions;
using Market.Application.Common;
using Market.Application.Common.Exceptions;
using Market.Infrastructure.Database;
using Market.Shared.Constants;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Market.Infrastructure.Common;

/// <summary>
/// Reads the active company from the access token and confirms the membership in the database.
/// Scoped: the database is asked at most once per request.
/// </summary>
public sealed class CurrentTenantService(
    IHttpContextAccessor httpContextAccessor,
    IAppCurrentUser currentUser,
    DatabaseContext db,
    TenantContext tenantContext)
    : ICurrentTenantService
{
    private bool _loaded;
    private TenantMembership? _membership;

    public int? CompanyId =>
        int.TryParse(httpContextAccessor.HttpContext?.User.FindFirstValue(AppClaimTypes.CompanyId), out var id)
            ? id
            : null;

    public async Task<TenantMembership?> GetMembershipAsync(CancellationToken ct)
    {
        if (_loaded)
            return _membership;

        var companyId = CompanyId;
        var userId = currentUser.UserId;

        if (companyId is not null && userId is not null)
        {
            // The tenant filter is not set yet (it is set below), so it is switched off for this one query
            _membership = await db.CompanyMembers
                .IgnoreQueryFilters([QueryFilters.Tenant])
                .AsNoTracking()
                .Where(m => m.CompanyId == companyId
                            && m.UserId == userId
                            && m.IsActive
                            && m.Company!.IsActive)
                .Select(m => new TenantMembership(m.CompanyId, m.UserId, m.Id, m.Role))
                .FirstOrDefaultAsync(ct);
        }

        // From now on queries of this request see the data of this company only
        if (_membership is not null)
            tenantContext.Set(_membership.CompanyId);

        _loaded = true;
        return _membership;
    }

    public async Task<TenantMembership> RequireMembershipAsync(CancellationToken ct, params CompanyRole[] allowedRoles)
    {
        var membership = await GetMembershipAsync(ct)
            ?? throw new MarketForbiddenException("Niste aktivan član ove firme.");

        if (allowedRoles.Length > 0 && !allowedRoles.Contains(membership.Role))
            throw new MarketForbiddenException("Vaša uloga u firmi ne dozvoljava ovu akciju.");

        return membership;
    }
}
