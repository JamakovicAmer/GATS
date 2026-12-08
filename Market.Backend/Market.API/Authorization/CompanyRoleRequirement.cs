using Market.Application.Abstractions;
using Market.Domain.Entities.Companies;

namespace Market.API.Authorization;

/// <summary>
/// The user must be an active member of the active company with one of <see cref="AllowedRoles"/>.
/// </summary>
public sealed class CompanyRoleRequirement(params CompanyRole[] allowedRoles) : IAuthorizationRequirement
{
    public IReadOnlyCollection<CompanyRole> AllowedRoles { get; } = allowedRoles;
}

/// <summary>
/// Checks <see cref="CompanyRoleRequirement"/> against the database (via <see cref="ICurrentTenantService"/>),
/// not against the "company_role" claim: a removed member or a changed role takes effect immediately,
/// without waiting for the access token to expire. A failed check gives 403 (401 without a token).
/// </summary>
public sealed class CompanyRoleAuthorizationHandler(ICurrentTenantService tenant)
    : AuthorizationHandler<CompanyRoleRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        CompanyRoleRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated != true)
            return;

        var ct = (context.Resource as HttpContext)?.RequestAborted ?? CancellationToken.None;
        var membership = await tenant.GetMembershipAsync(ct);

        if (membership is not null && requirement.AllowedRoles.Contains(membership.Role))
            context.Succeed(requirement);
    }
}
