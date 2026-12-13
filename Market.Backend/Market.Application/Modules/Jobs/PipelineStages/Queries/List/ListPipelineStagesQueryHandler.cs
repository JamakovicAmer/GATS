using Market.Domain.Entities.Jobs;

namespace Market.Application.Modules.Jobs.PipelineStages.Queries.List;

public sealed class ListPipelineStagesQueryHandler(IAppDbContext ctx, ICurrentTenantService tenant)
    : IRequestHandler<ListPipelineStagesQuery, List<ListPipelineStagesQueryDto>>
{
    public async Task<List<ListPipelineStagesQueryDto>> Handle(ListPipelineStagesQuery request, CancellationToken ct)
    {
        await tenant.RequireMembershipAsync(ct);

        // the tenant filter hides posts of other companies, so they are 404 as well
        var exists = await ctx.JobPosts.AnyAsync(p => p.Id == request.JobPostId, ct);
        if (!exists)
            throw new MarketNotFoundException($"Oglas (ID={request.JobPostId}) nije pronađen.");

        return await ctx.PipelineStages
            .AsNoTracking()
            .Where(s => s.JobPostId == request.JobPostId)
            .OrderBy(s => s.SortOrder)
            .Select(s => new ListPipelineStagesQueryDto
            {
                Id = s.Id,
                Name = s.Name,
                SortOrder = s.SortOrder,
                StageType = s.StageType,
                IsSystem = s.StageType != PipelineStageType.Custom
            })
            .ToListAsync(ct);
    }
}
