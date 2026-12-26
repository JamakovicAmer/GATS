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

        // applications in a deleted (hidden) stage would disappear from the board
        if (await ctx.Applications.AnyAsync(a => a.CurrentStageId == stage.Id, ct))
            throw new MarketConflictException("Faza ima prijave i ne može se obrisati. Prvo premjestite prijave u drugu fazu.");

        // soft delete (see DatabaseContext); the other stages close the gap
        ctx.PipelineStages.Remove(stage);
        PipelineStageRules.Renumber(post.Stages.Where(s => s.Id != stage.Id));

        await ctx.SaveChangesAsync(ct);
    }
}
