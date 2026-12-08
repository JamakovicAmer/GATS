namespace Market.Application.Modules.Companies.Queries.GetCurrent;

public sealed class GetCurrentCompanyQueryHandler(IAppDbContext ctx, ICurrentTenantService tenant)
    : IRequestHandler<GetCurrentCompanyQuery, GetCurrentCompanyQueryDto>
{
    public async Task<GetCurrentCompanyQueryDto> Handle(GetCurrentCompanyQuery request, CancellationToken ct)
    {
        // The endpoint policy already requires a membership; checked again so the handler is safe on its own
        var membership = await tenant.RequireMembershipAsync(ct);

        return await ctx.Companies
            .AsNoTracking()
            .Where(c => c.Id == membership.CompanyId)
            .Select(c => new GetCurrentCompanyQueryDto
            {
                Id = c.Id,
                Name = c.Name,
                Slug = c.Slug,
                Description = c.Description,
                Mission = c.Mission,
                Vision = c.Vision,
                IndustryId = c.IndustryId,
                IndustryName = c.Industry!.Name,
                EmployeeCount = c.EmployeeCount,
                FoundedYear = c.FoundedYear,
                Website = c.Website,
                Email = c.Email,
                Phone = c.Phone,
                Address = c.Address,
                CityId = c.CityId,
                CityName = c.City!.Name,
                MyRole = membership.Role
            })
            .FirstAsync(ct);
    }
}
