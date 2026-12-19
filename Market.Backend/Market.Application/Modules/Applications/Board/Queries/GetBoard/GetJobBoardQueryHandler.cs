namespace Market.Application.Modules.Applications.Board.Queries.GetBoard;

public sealed class GetJobBoardQueryHandler(IAppDbContext ctx, ICurrentTenantService tenant)
    : IRequestHandler<GetJobBoardQuery, GetJobBoardQueryDto>
{
    public async Task<GetJobBoardQueryDto> Handle(GetJobBoardQuery request, CancellationToken ct)
    {
        await tenant.RequireMembershipAsync(ct);

        // the tenant filter limits everything below to the active company
        var post = await ctx.JobPosts
            .AsNoTracking()
            .Where(p => p.Id == request.JobPostId)
            .Select(p => new { p.Id, p.Title, p.Status })
            .FirstOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException($"Oglas (ID={request.JobPostId}) nije pronađen.");

        var stages = await ctx.PipelineStages
            .AsNoTracking()
            .Where(s => s.JobPostId == post.Id)
            .OrderBy(s => s.SortOrder)
            .Select(s => new { s.Id, s.Name, s.StageType })
            .ToListAsync(ct);

        // two queries instead of one big join: the board needs every stage, also the empty ones
        var cards = await ctx.Applications
            .AsNoTracking()
            .Where(a => a.JobPostId == post.Id && a.CurrentStageId != null)
            .OrderBy(a => a.AppliedAtUtc)
            .Select(a => new
            {
                StageId = a.CurrentStageId!.Value,
                Card = new BoardCardDto
                {
                    ApplicationId = a.Id,
                    ApplicantName = a.Applicant!.FirstName + " " + a.Applicant.LastName,
                    CityName = a.Applicant.City!.Name,
                    DesiredSalaryMin = a.DesiredSalaryMin,
                    DesiredSalaryMax = a.DesiredSalaryMax,
                    DesiredSalaryCurrencyCode = a.DesiredSalaryCurrency!.Code,
                    AvailableFrom = a.AvailableFrom,
                    AppliedAtUtc = a.AppliedAtUtc
                }
            })
            .ToListAsync(ct);

        var byStage = cards.ToLookup(c => c.StageId, c => c.Card);

        return new GetJobBoardQueryDto
        {
            JobPostId = post.Id,
            JobTitle = post.Title,
            JobStatus = post.Status,
            Columns = stages.Select(s => new BoardColumnDto
            {
                StageId = s.Id,
                Name = s.Name,
                StageType = s.StageType,
                Cards = byStage[s.Id].ToList()
            }).ToList()
        };
    }
}
