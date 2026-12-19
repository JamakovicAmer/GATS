namespace Market.Application.Modules.Jobs.JobPosts.Queries.GetById;

public sealed class GetJobPostByIdQueryHandler(IAppDbContext ctx, ICurrentTenantService tenant)
    : IRequestHandler<GetJobPostByIdQuery, GetJobPostByIdQueryDto>
{
    public async Task<GetJobPostByIdQueryDto> Handle(GetJobPostByIdQuery request, CancellationToken ct)
    {
        await tenant.RequireMembershipAsync(ct);

        return await ctx.JobPosts
            .AsNoTracking()
            .Where(p => p.Id == request.Id)
            .Select(p => new GetJobPostByIdQueryDto
            {
                Id = p.Id,
                Title = p.Title,
                Description = p.Description,
                Status = p.Status,
                CityId = p.CityId,
                CityName = p.City!.Name,
                JobCategoryId = p.JobCategoryId,
                JobCategoryName = p.JobCategory!.Name,
                EmploymentTypeId = p.EmploymentTypeId,
                EmploymentTypeName = p.EmploymentType!.Name,
                SeniorityLevelId = p.SeniorityLevelId,
                SeniorityLevelName = p.SeniorityLevel!.Name,
                WorkModeId = p.WorkModeId,
                WorkModeName = p.WorkMode!.Name,
                SalaryMin = p.SalaryMin,
                SalaryMax = p.SalaryMax,
                SalaryCurrencyId = p.SalaryCurrencyId,
                SalaryCurrencyCode = p.SalaryCurrency!.Code,
                IsSalaryGross = p.IsSalaryGross,
                IsSalaryPublic = p.IsSalaryPublic,
                OpenPositions = p.OpenPositions,
                ApplicationDeadlineUtc = p.ApplicationDeadlineUtc,
                PublishedAtUtc = p.PublishedAtUtc,
                ClosedAtUtc = p.ClosedAtUtc,
                CreatedAtUtc = p.CreatedAtUtc,
                PublicToken = p.PublicToken,
                CreatedBy = p.CreatedByUser!.Firstname + " " + p.CreatedByUser.Lastname
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException($"Oglas (ID={request.Id}) nije pronađen.");
    }
}
