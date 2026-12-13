using Market.Application.Modules.Jobs.PipelineStages.Common;

namespace Market.Application.Modules.Jobs.PipelineStages.Commands.Delete;

public sealed class DeletePipelineStageCommandHandler(IAppDbContext ctx, ICurrentTenantService tenant)
    : IRequestHandler<DeletePipelineStageCommand>
{
    public async Task Handle(DeletePipelineStageCommand request, CancellationToken ct)
    {
        await tenant.RequireMembershipAsync(ct, CompanyRole.Owner, CompanyRole.Recruiter);

        var post = await PipelineStageRules.LoadEditablePostAsync(ctx, request.JobPostId, ct);
        var stage = PipelineStageRules.GetCustomStage(post, request.Id);

        // soft delete (see DatabaseContext); the other stages close the gap
        ctx.PipelineStages.Remove(stage);
        PipelineStageRules.Renumber(post.Stages.Where(s => s.Id != stage.Id));

        await ctx.SaveChangesAsync(ct);
    }
}
