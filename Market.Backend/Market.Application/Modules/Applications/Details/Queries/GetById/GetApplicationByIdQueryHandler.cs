using Market.Application.Modules.Applications.Common;

namespace Market.Application.Modules.Applications.Details.Queries.GetById;

public sealed class GetApplicationByIdQueryHandler(
    IAppDbContext ctx,
    ICurrentTenantService tenant,
    ICurrencyConverter converter,
    TimeProvider timeProvider)
    : IRequestHandler<GetApplicationByIdQuery, GetApplicationByIdQueryDto>
{
    public async Task<GetApplicationByIdQueryDto> Handle(GetApplicationByIdQuery request, CancellationToken ct)
    {
        await tenant.RequireMembershipAsync(ct);

        // the tenant filter returns nothing for an application of another company (404)
        var dto = await ctx.Applications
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
                JobSalaryMin = a.JobPost != null ? a.JobPost.SalaryMin : null,
                JobSalaryMax = a.JobPost != null ? a.JobPost.SalaryMax : null,
                JobSalaryCurrencyCode = a.JobPost != null ? a.JobPost.SalaryCurrency!.Code : null,
                AvailableFrom = a.AvailableFrom,
                AppliedAtUtc = a.AppliedAtUtc,
                CvFileName = a.CvFileName,
                CvFileSizeBytes = a.CvFileSizeBytes
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException($"Prijava (ID={request.Id}) nije pronađena.");

        await CompareSalaryAsync(dto, ct);
        return dto;
    }

    /// <summary>
    /// Converts the desired salary to the post's currency at today's rate and compares the two ranges.
    /// The rate of the day is used (not the rate on the application date), because the team decides now.
    /// </summary>
    private async Task CompareSalaryAsync(GetApplicationByIdQueryDto dto, CancellationToken ct)
    {
        if (dto.JobSalaryCurrencyCode is null || (dto.JobSalaryMin is null && dto.JobSalaryMax is null))
        {
            dto.SalaryFit = SalaryFit.NoJobSalary;
            return;
        }

        if (dto.DesiredSalaryCurrencyCode == dto.JobSalaryCurrencyCode)
        {
            dto.DesiredSalaryMinInJobCurrency = dto.DesiredSalaryMin;
            dto.DesiredSalaryMaxInJobCurrency = dto.DesiredSalaryMax;
        }
        else
        {
            var now = timeProvider.GetUtcNow().UtcDateTime;
            dto.DesiredSalaryMinInJobCurrency = (await converter.ConvertAsync(
                dto.DesiredSalaryMin, dto.DesiredSalaryCurrencyCode, dto.JobSalaryCurrencyCode, now, ct)).ConvertedAmount;
            dto.DesiredSalaryMaxInJobCurrency = (await converter.ConvertAsync(
                dto.DesiredSalaryMax, dto.DesiredSalaryCurrencyCode, dto.JobSalaryCurrencyCode, now, ct)).ConvertedAmount;
        }

        dto.SalaryFit = SalaryComparison.Compare(
            dto.DesiredSalaryMinInJobCurrency.Value, dto.DesiredSalaryMaxInJobCurrency.Value, dto.JobSalaryMin, dto.JobSalaryMax);
    }
}
