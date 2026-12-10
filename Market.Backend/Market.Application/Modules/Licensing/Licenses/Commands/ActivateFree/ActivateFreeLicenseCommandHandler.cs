using Market.Application.Modules.Licensing.Common;
using Market.Domain.Entities.Licensing;

namespace Market.Application.Modules.Licensing.Licenses.Commands.ActivateFree;

/// <summary>
/// "Once per company" counts every free license the company ever had, also a cancelled or expired one.
/// A unique index on CompanyLicenses (CompanyId where IsFree = 1) is the last guard against two parallel requests.
/// </summary>
public sealed class ActivateFreeLicenseCommandHandler(IAppDbContext ctx, ICurrentTenantService tenant, TimeProvider time)
    : IRequestHandler<ActivateFreeLicenseCommand, ActivateFreeLicenseCommandDto>
{
    public async Task<ActivateFreeLicenseCommandDto> Handle(ActivateFreeLicenseCommand request, CancellationToken ct)
    {
        var membership = await tenant.RequireMembershipAsync(ct, CompanyRole.Owner);
        var nowUtc = time.GetUtcNow().UtcDateTime;

        var plan = await ctx.LicensePlans.FirstOrDefaultAsync(p => p.IsFree && p.IsActive, ct)
            ?? throw new MarketNotFoundException("Besplatan plan trenutno nije dostupan.");

        if (await ctx.CompanyLicenses.AnyAsync(l => l.IsFree, ct))
            throw new MarketConflictException("Firma je već iskoristila besplatan plan.");

        if (await ctx.CompanyLicenses.ValidAt(nowUtc).AnyAsync(ct))
            throw new MarketConflictException("Firma već ima aktivnu licencu.");

        var license = new CompanyLicenseEntity
        {
            CompanyId = membership.CompanyId,
            LicensePlanId = plan.Id,
            PlanName = plan.Name,
            PlanPrice = 0m,
            PlanCurrencyId = plan.PriceCurrencyId,
            MaxActiveJobPosts = plan.MaxActiveJobPosts,
            IsFree = true,
            StartsAtUtc = nowUtc,
            EndsAtUtc = nowUtc.AddDays(plan.DurationDays),
            Status = LicenseStatus.Active
        };

        // no payment transaction: nothing was paid, so there is also nothing to refund
        ctx.CompanyLicenses.Add(license);
        await ctx.SaveChangesAsync(ct);

        return new ActivateFreeLicenseCommandDto
        {
            LicenseId = license.Id,
            PlanName = license.PlanName,
            EndsAtUtc = license.EndsAtUtc
        };
    }
}
