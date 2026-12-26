using Market.Application.Modules.Applications.Common;
using Market.Application.Modules.Companies.Settings.Common;
using Market.Domain.Entities.Applications;
using Market.Domain.Entities.Jobs;
using Microsoft.Extensions.Logging;

namespace Market.Application.Modules.Applications.Decision.Commands.Decide;

public sealed class DecideApplicationCommandHandler(
    IAppDbContext ctx,
    ICurrentTenantService tenant,
    IEmailSender emailSender,
    TimeProvider timeProvider,
    ILogger<DecideApplicationCommandHandler> logger)
    : IRequestHandler<DecideApplicationCommand, DecideApplicationCommandDto>
{
    public async Task<DecideApplicationCommandDto> Handle(DecideApplicationCommand request, CancellationToken ct)
    {
        var membership = await tenant.RequireMembershipAsync(ct, CompanyRole.Owner, CompanyRole.Recruiter);

        var application = await ctx.Applications
            .Include(a => a.Applicant)
            .Include(a => a.JobPost)
            .Include(a => a.CurrentStage)
            .FirstOrDefaultAsync(a => a.Id == request.ApplicationId, ct)
            ?? throw new MarketNotFoundException($"Prijava (ID={request.ApplicationId}) nije pronađena.");

        // applications without a job post (#37) do not exist yet
        if (application.JobPost is null)
            throw new InvalidOperationException($"Application {application.Id} has no job post.");

        if (application.JobPost.Status == JobPostStatus.Archived)
            throw new MarketConflictException("Prijave arhiviranog oglasa se ne mogu pomjerati.");

        if (ApplicationRules.IsFinal(application.CurrentStage))
            throw new MarketConflictException("Prijava je već u fazi Zaposlen ili Odbijen.");

        var targetType = request.Decision == ApplicationDecision.Hire ? PipelineStageType.Hired : PipelineStageType.Rejected;
        var target = await ctx.PipelineStages
            .FirstAsync(s => s.JobPostId == application.JobPostId && s.StageType == targetType, ct);

        var nowUtc = timeProvider.GetUtcNow().UtcDateTime;
        ctx.ApplicationStageHistory.Add(new ApplicationStageHistoryEntity
        {
            CompanyId = application.CompanyId,
            ApplicationId = application.Id,
            FromStageId = application.CurrentStageId,
            ToStageId = target.Id,
            ChangedByUserId = membership.UserId,
            ChangedAtUtc = nowUtc
        });
        application.CurrentStageId = target.Id;

        // #30: the hire that fills the last open position closes the post (same save as the hire)
        var post = application.JobPost;
        var jobPostClosed = false;
        if (request.Decision == ApplicationDecision.Hire && post.Status == JobPostStatus.Published)
        {
            var hiredBefore = await ctx.Applications
                .CountAsync(a => a.JobPostId == post.Id && a.CurrentStageId == target.Id, ct);

            if (ApplicationRules.FillsAllPositions(hiredBefore, post.OpenPositions))
            {
                post.Status = JobPostStatus.Closed;
                post.ClosedAtUtc = nowUtc;
                jobPostClosed = true;
            }
        }

        await ctx.SaveChangesAsync(ct);

        var kind = request.Decision == ApplicationDecision.Hire ? CandidateEmailKind.Hired : CandidateEmailKind.Rejected;
        await SendDecisionEmailAsync(application, kind);

        return new DecideApplicationCommandDto { JobPostClosed = jobPostClosed };
    }

    /// <summary>The decision is already saved; a mail server problem is only logged (same as the confirmation email).</summary>
    private async Task SendDecisionEmailAsync(ApplicationEntity application, CandidateEmailKind kind)
    {
        try
        {
            var companyName = await ctx.Companies
                .Where(c => c.Id == application.CompanyId)
                .Select(c => c.Name)
                .FirstAsync(CancellationToken.None);
            var template = await CompanySettingsReader.GetEmailTemplateAsync(ctx, application.CompanyId, kind, CancellationToken.None);
            var jobTitle = application.JobPost!.Title;
            var html = CandidateEmails.RenderHtml(template, application.Applicant!.FirstName, jobTitle, companyName);

            await emailSender.SendAsync(application.Applicant.Email, CandidateEmails.Subject(kind, jobTitle), html, CancellationToken.None);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Decision email for application {ApplicationId} was not sent.", application.Id);
        }
    }
}
