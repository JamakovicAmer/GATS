using Market.Application.Modules.Jobs.JobPosts.Common;
using Market.Domain.Entities.Jobs;

namespace Market.Application.Modules.Jobs.JobPosts.Commands.ChangeStatus;

public sealed class ChangeJobPostStatusCommandHandler(IAppDbContext ctx, ICurrentTenantService tenant, TimeProvider time)
    : IRequestHandler<ChangeJobPostStatusCommand>
{
    public async Task Handle(ChangeJobPostStatusCommand request, CancellationToken ct)
    {
        await tenant.RequireMembershipAsync(ct, CompanyRole.Owner, CompanyRole.Recruiter);
        var nowUtc = time.GetUtcNow().UtcDateTime;

        var post = await ctx.JobPosts.FirstOrDefaultAsync(p => p.Id == request.Id, ct)
            ?? throw new MarketNotFoundException($"Oglas (ID={request.Id}) nije pronađen.");

        switch (request.Action)
        {
            case JobPostStatusAction.Publish:
                Require(post, JobPostStatus.Draft, "Objaviti se može samo nacrt oglasa.");
                // a post that nobody can apply to any more would be published for nothing
                if (post.ApplicationDeadlineUtc < nowUtc)
                    throw new MarketConflictException("Rok za prijave je prošao. Produžite rok pa objavite oglas.");
                // Flow 2: valid license and a free place in the plan limit
                JobPublishingRules.EnsureCanPublish(await JobPublishingRules.GetStateAsync(ctx, nowUtc, ct));
                post.Status = JobPostStatus.Published;
                post.PublishedAtUtc = nowUtc;
                break;

            case JobPostStatusAction.Close:
                Require(post, JobPostStatus.Published, "Zatvoriti se može samo objavljen oglas.");
                post.Status = JobPostStatus.Closed;
                post.ClosedAtUtc = nowUtc;
                break;

            case JobPostStatusAction.Archive:
                Require(post, JobPostStatus.Closed, "Arhivirati se može samo zatvoren oglas.");
                post.Status = JobPostStatus.Archived;
                break;

            default:
                throw new ArgumentOutOfRangeException(nameof(request), request.Action, "Unknown action.");
        }

        await ctx.SaveChangesAsync(ct);
    }

    private static void Require(JobPostEntity post, JobPostStatus expected, string message)
    {
        if (post.Status != expected)
            throw new MarketConflictException(message);
    }
}
