namespace Market.Application.Modules.Applications.Ratings.Queries.Summary;

public sealed class GetApplicationRatingsQueryHandler(IAppDbContext ctx, ICurrentTenantService tenant)
    : IRequestHandler<GetApplicationRatingsQuery, GetApplicationRatingsQueryDto>
{
    public async Task<GetApplicationRatingsQueryDto> Handle(GetApplicationRatingsQuery request, CancellationToken ct)
    {
        var membership = await tenant.RequireMembershipAsync(ct);

        var exists = await ctx.Applications.AnyAsync(a => a.Id == request.ApplicationId, ct);
        if (!exists)
            throw new MarketNotFoundException($"Prijava (ID={request.ApplicationId}) nije pronađena.");

        var ratings = await ctx.ApplicationRatings
            .AsNoTracking()
            .Where(r => r.ApplicationId == request.ApplicationId)
            .Select(r => new { r.RatedByUserId, r.Score })
            .ToListAsync(ct);

        return new GetApplicationRatingsQueryDto
        {
            Average = ratings.Count == 0
                ? null
                : Math.Round((decimal)ratings.Average(r => r.Score), 1, MidpointRounding.AwayFromZero),
            Count = ratings.Count,
            MyScore = ratings.FirstOrDefault(r => r.RatedByUserId == membership.UserId)?.Score
        };
    }
}
