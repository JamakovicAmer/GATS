using Market.Application.Modules.Jobs.PipelineStages.Common;
using Market.Domain.Entities.Jobs;

namespace Market.Application.Modules.Jobs.PipelineStages.Commands.Add;

public sealed class AddPipelineStageCommandHandler(IAppDbContext ctx, ICurrentTenantService tenant)
    : IRequestHandler<AddPipelineStageCommand, int>
{
    public async Task<int> Handle(AddPipelineStageCommand request, CancellationToken ct)
    {
        await tenant.RequireMembershipAsync(ct, CompanyRole.Owner, CompanyRole.Recruiter);

        var post = await PipelineStageRules.LoadEditablePostAsync(ctx, request.JobPostId, ct);
        var name = request.Name.Trim();

        if (post.Stages.Count(s => !s.IsSystem) >= PipelineStageEntity.Constraints.MaxCustomStages)
            throw new MarketBusinessRuleException(
                "pipeline.stage_limit",
                $"Oglas može imati najviše {PipelineStageEntity.Constraints.MaxCustomStages} vlastitih faza.");

        PipelineStageRules.EnsureUniqueName(post, name);

        // a high SortOrder puts it after the other custom stages; Renumber closes the gaps
        var stage = new PipelineStageEntity
        {
            Name = name,
            StageType = PipelineStageType.Custom,
            SortOrder = int.MaxValue
        };
        post.Stages.Add(stage);
        PipelineStageRules.Renumber(post.Stages);

        await ctx.SaveChangesAsync(ct);
        return stage.Id;
    }
}
