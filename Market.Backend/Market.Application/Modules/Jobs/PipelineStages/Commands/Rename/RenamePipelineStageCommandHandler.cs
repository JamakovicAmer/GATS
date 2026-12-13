using Market.Application.Modules.Jobs.PipelineStages.Common;

namespace Market.Application.Modules.Jobs.PipelineStages.Commands.Rename;

public sealed class RenamePipelineStageCommandHandler(IAppDbContext ctx, ICurrentTenantService tenant)
    : IRequestHandler<RenamePipelineStageCommand>
{
    public async Task Handle(RenamePipelineStageCommand request, CancellationToken ct)
    {
        await tenant.RequireMembershipAsync(ct, CompanyRole.Owner, CompanyRole.Recruiter);

        var post = await PipelineStageRules.LoadEditablePostAsync(ctx, request.JobPostId, ct);
        var stage = PipelineStageRules.GetCustomStage(post, request.Id);
        var name = request.Name.Trim();

        PipelineStageRules.EnsureUniqueName(post, name, exceptStageId: stage.Id);

        stage.Name = name;
        await ctx.SaveChangesAsync(ct);
    }
}
