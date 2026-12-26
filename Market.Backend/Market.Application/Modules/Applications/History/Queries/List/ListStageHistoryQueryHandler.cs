namespace Market.Application.Modules.Applications.History.Queries.List;

public sealed class ListStageHistoryQueryHandler(IAppDbContext ctx, ICurrentTenantService tenant)
    : IRequestHandler<ListStageHistoryQuery, List<ListStageHistoryQueryDto>>
{
    public async Task<List<ListStageHistoryQueryDto>> Handle(ListStageHistoryQuery request, CancellationToken ct)
    {
        await tenant.RequireMembershipAsync(ct);

        var exists = await ctx.Applications.AnyAsync(a => a.Id == request.ApplicationId, ct);
        if (!exists)
            throw new MarketNotFoundException($"Prijava (ID={request.ApplicationId}) nije pronađena.");

        var rows = await ctx.ApplicationStageHistory
            .AsNoTracking()
            .Where(h => h.ApplicationId == request.ApplicationId)
            .OrderBy(h => h.ChangedAtUtc)
            .ThenBy(h => h.Id)
            .Select(h => new
            {
                h.Id,
                h.FromStageId,
                h.ToStageId,
                ChangedByName = h.ChangedByUser != null ? h.ChangedByUser.Firstname + " " + h.ChangedByUser.Lastname : null,
                h.ChangedAtUtc
            })
            .ToListAsync(ct);

        // a custom stage can be deleted later (soft delete); the history still shows its name
        var stageIds = rows.SelectMany(r => new[] { r.FromStageId, (int?)r.ToStageId }).OfType<int>().Distinct().ToList();
        var stages = await ctx.PipelineStages
            .IgnoreQueryFilters([QueryFilters.SoftDelete])
            .AsNoTracking()
            .Where(s => stageIds.Contains(s.Id))
            .Select(s => new { s.Id, s.Name, s.StageType })
            .ToDictionaryAsync(s => s.Id, ct);

        return rows.Select(r => new ListStageHistoryQueryDto
        {
            Id = r.Id,
            FromStageName = r.FromStageId is int from ? stages[from].Name : null,
            FromStageType = r.FromStageId is int fromType ? stages[fromType].StageType : null,
            ToStageName = stages[r.ToStageId].Name,
            ToStageType = stages[r.ToStageId].StageType,
            ChangedByName = r.ChangedByName,
            ChangedAtUtc = r.ChangedAtUtc
        }).ToList();
    }
}
