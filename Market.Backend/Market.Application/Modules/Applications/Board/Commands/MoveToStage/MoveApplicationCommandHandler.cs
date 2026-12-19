using Market.Domain.Entities.Jobs;

namespace Market.Application.Modules.Applications.Board.Commands.MoveToStage;

public sealed class MoveApplicationCommandHandler(IAppDbContext ctx, ICurrentTenantService tenant)
    : IRequestHandler<MoveApplicationCommand>
{
    public async Task Handle(MoveApplicationCommand request, CancellationToken ct)
    {
        await tenant.RequireMembershipAsync(ct, CompanyRole.Owner, CompanyRole.Recruiter);

        var application = await ctx.Applications
            .Include(a => a.JobPost)
            .FirstOrDefaultAsync(a => a.Id == request.ApplicationId, ct)
            ?? throw new MarketNotFoundException($"Prijava (ID={request.ApplicationId}) nije pronađena.");

        // a stage of another post (even of the same company) is not a valid target
        var stage = await ctx.PipelineStages
            .FirstOrDefaultAsync(s => s.Id == request.StageId && s.JobPostId == application.JobPostId, ct)
            ?? throw new MarketNotFoundException($"Faza (ID={request.StageId}) nije pronađena na ovom oglasu.");

        if (application.JobPost?.Status == JobPostStatus.Archived)
            throw new MarketConflictException("Prijave arhiviranog oglasa se ne mogu pomjerati.");

        if (stage.StageType is PipelineStageType.Hired or PipelineStageType.Rejected)
            throw new MarketConflictException("Zapošljavanje i odbijanje se rade posebnom akcijom uz potvrdu.");

        if (application.CurrentStageId == stage.Id)
            return;

        application.CurrentStageId = stage.Id;
        await ctx.SaveChangesAsync(ct);
    }
}
