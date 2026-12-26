using Market.Application.Modules.Applications.Common;
using Market.Domain.Entities.Applications;
using Market.Domain.Entities.Jobs;

namespace Market.Application.Modules.Applications.Board.Commands.MoveToStage;

public sealed class MoveApplicationCommandHandler(IAppDbContext ctx, ICurrentTenantService tenant, TimeProvider timeProvider)
    : IRequestHandler<MoveApplicationCommand>
{
    public async Task Handle(MoveApplicationCommand request, CancellationToken ct)
    {
        var membership = await tenant.RequireMembershipAsync(ct, CompanyRole.Owner, CompanyRole.Recruiter);

        var application = await ctx.Applications
            .Include(a => a.JobPost)
            .Include(a => a.CurrentStage)
            .FirstOrDefaultAsync(a => a.Id == request.ApplicationId, ct)
            ?? throw new MarketNotFoundException($"Prijava (ID={request.ApplicationId}) nije pronađena.");

        // a stage of another post (even of the same company) is not a valid target
        var stage = await ctx.PipelineStages
            .FirstOrDefaultAsync(s => s.Id == request.StageId && s.JobPostId == application.JobPostId, ct)
            ?? throw new MarketNotFoundException($"Faza (ID={request.StageId}) nije pronađena na ovom oglasu.");

        if (application.JobPost?.Status == JobPostStatus.Archived)
            throw new MarketConflictException("Prijave arhiviranog oglasa se ne mogu pomjerati.");

        if (stage.StageType is PipelineStageType.Hired or PipelineStageType.Rejected)
            throw new MarketConflictException("Prijava se ne može premjestiti u fazu Zaposlen ili Odbijen.");

        // a decision is not undone by dragging the card
        if (ApplicationRules.IsFinal(application.CurrentStage))
            throw new MarketConflictException("Prijava je već u fazi Zaposlen ili Odbijen.");

        if (application.CurrentStageId == stage.Id)
            return;

        // the history row and the new stage are saved together, so the history never misses a move
        ctx.ApplicationStageHistory.Add(new ApplicationStageHistoryEntity
        {
            CompanyId = application.CompanyId,
            ApplicationId = application.Id,
            FromStageId = application.CurrentStageId,
            ToStageId = stage.Id,
            ChangedByUserId = membership.UserId,
            ChangedAtUtc = timeProvider.GetUtcNow().UtcDateTime
        });

        application.CurrentStageId = stage.Id;
        await ctx.SaveChangesAsync(ct);
    }
}
