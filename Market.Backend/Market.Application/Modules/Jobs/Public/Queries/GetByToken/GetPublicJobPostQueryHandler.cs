using Market.Application.Modules.Jobs.Public.Common;

namespace Market.Application.Modules.Jobs.Public.Queries.GetByToken;

public sealed class GetPublicJobPostQueryHandler(IAppDbContext ctx, TimeProvider time)
    : IRequestHandler<GetPublicJobPostQuery, GetPublicJobPostQueryDto>
{
    public async Task<GetPublicJobPostQueryDto> Handle(GetPublicJobPostQuery request, CancellationToken ct)
    {
        var nowUtc = time.GetUtcNow().UtcDateTime;

        // the same 404 for an unknown token and for a post that is no longer open, so the page reveals nothing
        return await PublicJobPosts.Visible(ctx, nowUtc)
            .AsNoTracking()
            .Where(p => p.PublicToken == request.Token)
            .Select(p => new GetPublicJobPostQueryDto
            {
                Token = p.PublicToken,
                Title = p.Title,
                Description = p.Description,
                CityName = p.City!.Name,
                CountryCode = p.City.CountryCode,
                JobCategoryName = p.JobCategory!.Name,
                EmploymentTypeName = p.EmploymentType!.Name,
                SeniorityLevelName = p.SeniorityLevel!.Name,
                WorkModeName = p.WorkMode!.Name,
                SalaryMin = p.IsSalaryPublic ? p.SalaryMin : null,
                SalaryMax = p.IsSalaryPublic ? p.SalaryMax : null,
                SalaryCurrencyCode = p.IsSalaryPublic && (p.SalaryMin != null || p.SalaryMax != null)
                    ? p.SalaryCurrency!.Code
                    : null,
                IsSalaryGross = p.IsSalaryPublic && (p.SalaryMin != null || p.SalaryMax != null)
                    ? p.IsSalaryGross
                    : null,
                OpenPositions = p.OpenPositions,
                ApplicationDeadlineUtc = p.ApplicationDeadlineUtc,
                PublishedAtUtc = p.PublishedAtUtc!.Value,
                Company = new PublicCompanyDto
                {
                    Name = p.Company!.Name,
                    Slug = p.Company.Slug,
                    Description = p.Company.Description,
                    IndustryName = p.Company.Industry!.Name,
                    CityName = p.Company.City!.Name,
                    EmployeeCount = p.Company.EmployeeCount,
                    Website = p.Company.Website,
                    LogoUrl = p.Company.LogoUrl
                }
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException("Oglas nije pronađen ili više nije otvoren za prijave.");
    }
}
