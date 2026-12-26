using Market.Domain.Entities.Applications;

namespace Market.Application.Modules.Applications.Ratings.Commands.Rate;

public sealed class RateApplicationCommandHandler(IAppDbContext ctx, ICurrentTenantService tenant)
    : IRequestHandler<RateApplicationCommand>
{
    public async Task Handle(RateApplicationCommand request, CancellationToken ct)
    {
        var membership = await tenant.RequireMembershipAsync(ct, CompanyRole.Owner, CompanyRole.Recruiter);

        var exists = await ctx.Applications.AnyAsync(a => a.Id == request.ApplicationId, ct);
        if (!exists)
            throw new MarketNotFoundException($"Prijava (ID={request.ApplicationId}) nije pronađena.");

        var rating = await ctx.ApplicationRatings.FirstOrDefaultAsync(
            r => r.ApplicationId == request.ApplicationId && r.RatedByUserId == membership.UserId, ct);

        if (rating is null)
        {
            ctx.ApplicationRatings.Add(new ApplicationRatingEntity
            {
                CompanyId = membership.CompanyId,
                ApplicationId = request.ApplicationId,
                RatedByUserId = membership.UserId,
                Score = (byte)request.Score
            });
        }
        else
        {
            rating.Score = (byte)request.Score;
        }

        await ctx.SaveChangesAsync(ct);
    }
}
