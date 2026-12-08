namespace Market.Application.Modules.Companies.Queries.GetMy;

public sealed class GetMyCompaniesQueryHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    ICurrentTenantService tenant)
    : IRequestHandler<GetMyCompaniesQuery, List<GetMyCompaniesQueryDto>>
{
    public async Task<List<GetMyCompaniesQueryDto>> Handle(GetMyCompaniesQuery request, CancellationToken ct)
    {
        var userId = currentUser.UserId ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");
        var activeCompanyId = tenant.CompanyId;

        // Memberships of the user in all companies, so the tenant filter is switched off
        return await ctx.CompanyMembers
            .IgnoreQueryFilters([QueryFilters.Tenant])
            .AsNoTracking()
            .Where(m => m.UserId == userId && m.IsActive && m.Company!.IsActive)
            .OrderBy(m => m.Company!.Name)
            .Select(m => new GetMyCompaniesQueryDto
            {
                CompanyId = m.CompanyId,
                Name = m.Company!.Name,
                Slug = m.Company.Slug,
                Role = m.Role,
                IsActive = m.CompanyId == activeCompanyId
            })
            .ToListAsync(ct);
    }
}
