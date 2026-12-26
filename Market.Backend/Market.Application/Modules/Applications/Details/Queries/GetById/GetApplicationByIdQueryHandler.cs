namespace Market.Application.Modules.Applications.Details.Queries.GetById;

public sealed class GetApplicationByIdQueryHandler(IAppDbContext ctx, ICurrentTenantService tenant)
    : IRequestHandler<GetApplicationByIdQuery, GetApplicationByIdQueryDto>
{
    public async Task<GetApplicationByIdQueryDto> Handle(GetApplicationByIdQuery request, CancellationToken ct)
    {
        await tenant.RequireMembershipAsync(ct);

        // the tenant filter returns nothing for an application of another company (404)
        return await ctx.Applications
            .AsNoTracking()
            .Where(a => a.Id == request.Id)
            .Select(a => new GetApplicationByIdQueryDto
            {
                Id = a.Id,
                FirstName = a.Applicant!.FirstName,
                LastName = a.Applicant.LastName,
                Email = a.Applicant.Email,
                Phone = a.Applicant.Phone,
                CityName = a.Applicant.City!.Name,
                LinkedInUrl = a.Applicant.LinkedInUrl,
                PortfolioUrl = a.Applicant.PortfolioUrl,
                JobPostId = a.JobPostId,
                JobTitle = a.JobPost != null ? a.JobPost.Title : null,
                CurrentStageId = a.CurrentStageId,
                CurrentStageName = a.CurrentStage != null ? a.CurrentStage.Name : null,
                CurrentStageType = a.CurrentStage != null ? a.CurrentStage.StageType : null,
                CoverLetter = a.CoverLetter,
                DesiredSalaryMin = a.DesiredSalaryMin,
                DesiredSalaryMax = a.DesiredSalaryMax,
                DesiredSalaryCurrencyCode = a.DesiredSalaryCurrency!.Code,
                AvailableFrom = a.AvailableFrom,
                AppliedAtUtc = a.AppliedAtUtc,
                CvFileName = a.CvFileName,
                CvFileSizeBytes = a.CvFileSizeBytes
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException($"Prijava (ID={request.Id}) nije pronađena.");
    }
}
