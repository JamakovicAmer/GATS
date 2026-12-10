using Market.Application.Modules.Licensing.Common;
using Market.Domain.Entities.Licensing;

namespace Market.Application.Modules.Licensing.Licenses.Queries.GetCurrent;

public sealed class GetCurrentLicenseQueryHandler(IAppDbContext ctx, ICurrentTenantService tenant, TimeProvider time)
    : IRequestHandler<GetCurrentLicenseQuery, GetCurrentLicenseQueryDto>
{
    public async Task<GetCurrentLicenseQueryDto> Handle(GetCurrentLicenseQuery request, CancellationToken ct)
    {
        // every member may see it (the dashboard shows it to the whole team)
        await tenant.RequireMembershipAsync(ct);
        var nowUtc = time.GetUtcNow().UtcDateTime;

        var license = await ctx.CompanyLicenses
            .AsNoTracking()
            .ValidAt(nowUtc)
            .OrderByDescending(l => l.EndsAtUtc)
            .Select(l => new
            {
                l.Id,
                l.LicensePlanId,
                l.PlanName,
                l.IsFree,
                l.MaxActiveJobPosts,
                l.StartsAtUtc,
                l.EndsAtUtc,
                Payment = l.Transactions
                    .Where(t => t.Type == PaymentTransactionType.Payment)
                    .Select(t => new { t.Amount, t.Currency!.Code })
                    .FirstOrDefault()
            })
            .FirstOrDefaultAsync(ct);

        var freePlanUsed = await ctx.CompanyLicenses.AnyAsync(l => l.IsFree, ct);

        if (license is null)
            return new GetCurrentLicenseQueryDto { FreePlanUsed = freePlanUsed };

        return new GetCurrentLicenseQueryDto
        {
            FreePlanUsed = freePlanUsed,
            License = new CurrentLicenseDto
            {
                Id = license.Id,
                LicensePlanId = license.LicensePlanId,
                PlanName = license.PlanName,
                IsFree = license.IsFree,
                MaxActiveJobPosts = license.MaxActiveJobPosts,
                StartsAtUtc = license.StartsAtUtc,
                EndsAtUtc = license.EndsAtUtc,
                DaysLeft = (int)Math.Ceiling((license.EndsAtUtc - nowUtc).TotalDays),
                PaidAmount = license.Payment?.Amount,
                PaidCurrency = license.Payment?.Code
            }
        };
    }
}
