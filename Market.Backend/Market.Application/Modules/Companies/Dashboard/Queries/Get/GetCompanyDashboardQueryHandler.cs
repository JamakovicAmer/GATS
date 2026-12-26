using Market.Application.Modules.Jobs.JobPosts.Common;
using Market.Domain.Entities.Jobs;

namespace Market.Application.Modules.Companies.Dashboard.Queries.Get;

public sealed class GetCompanyDashboardQueryHandler(IAppDbContext ctx, ICurrentTenantService tenant, TimeProvider time)
    : IRequestHandler<GetCompanyDashboardQuery, GetCompanyDashboardQueryDto>
{
    public async Task<GetCompanyDashboardQueryDto> Handle(GetCompanyDashboardQuery request, CancellationToken ct)
    {
        await tenant.RequireMembershipAsync(ct);
        var nowUtc = time.GetUtcNow().UtcDateTime;

        // the tenant filter limits every query below to the active company
        var license = await JobPublishingRules.GetStateAsync(ctx, nowUtc, ct);

        var weekAgo = nowUtc.AddDays(-7);
        var newApplications = await ctx.Applications.CountAsync(a => a.AppliedAtUtc >= weekAgo, ct);

        var perStage = await ctx.Applications
            .Where(a => a.CurrentStage != null)
            .GroupBy(a => a.CurrentStage!.StageType)
            .Select(g => new { StageType = g.Key, Count = g.Count() })
            .ToListAsync(ct);
        int Count(PipelineStageType type) => perStage.FirstOrDefault(s => s.StageType == type)?.Count ?? 0;

        // time to hire = from applying to the history row that moved the application to Hired
        var hires = await ctx.Applications
            .Where(a => a.CurrentStage!.StageType == PipelineStageType.Hired)
            .Select(a => new
            {
                a.AppliedAtUtc,
                HiredAtUtc = a.StageHistory.Where(h => h.ToStageId == a.CurrentStageId).Max(h => (DateTime?)h.ChangedAtUtc)
            })
            .ToListAsync(ct);

        return new GetCompanyDashboardQueryDto
        {
            OpenJobPosts = license.PublishedCount,
            NewApplicationsLast7Days = newApplications,
            AverageDaysToHire = DashboardMath.AverageDays(
                hires.Where(h => h.HiredAtUtc is not null).Select(h => (h.AppliedAtUtc, h.HiredAtUtc!.Value))),
            AppliedCount = Count(PipelineStageType.Applied),
            CustomStagesCount = Count(PipelineStageType.Custom),
            HiredCount = Count(PipelineStageType.Hired),
            RejectedCount = Count(PipelineStageType.Rejected),
            LicensePlanName = license.PlanName,
            LicenseEndsAtUtc = license.LicenseEndsAtUtc
        };
    }
}
