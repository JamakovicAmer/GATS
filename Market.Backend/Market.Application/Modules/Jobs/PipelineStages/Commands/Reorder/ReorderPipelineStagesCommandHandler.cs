using Market.Application.Modules.Jobs.PipelineStages.Common;

namespace Market.Application.Modules.Jobs.PipelineStages.Commands.Reorder;

public sealed class ReorderPipelineStagesCommandHandler(IAppDbContext ctx, ICurrentTenantService tenant)
    : IRequestHandler<ReorderPipelineStagesCommand>
{
    public async Task Handle(ReorderPipelineStagesCommand request, CancellationToken ct)
    {
        await tenant.RequireMembershipAsync(ct, CompanyRole.Owner, CompanyRole.Recruiter);

        var post = await PipelineStageRules.LoadEditablePostAsync(ctx, request.JobPostId, ct);
        var custom = post.Stages.Where(s => !s.IsSystem).ToDictionary(s => s.Id);

        // the list was built from an older state (someone added or deleted a stage in the meantime)
        if (request.StageIds.Count != custom.Count || !request.StageIds.All(custom.ContainsKey))
            throw new MarketConflictException("Faze oglasa su se u međuvremenu promijenile. Osvježite stranicu i pokušajte ponovo.");

        for (var i = 0; i < request.StageIds.Count; i++)
            custom[request.StageIds[i]].SortOrder = i + 1;

        PipelineStageRules.Renumber(post.Stages);
        await ctx.SaveChangesAsync(ct);
    }
}
