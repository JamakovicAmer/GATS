namespace Market.Application.Modules.Companies.Commands.UpdateCurrent;

public sealed class UpdateCurrentCompanyCommandHandler(IAppDbContext ctx, ICurrentTenantService tenant)
    : IRequestHandler<UpdateCurrentCompanyCommand>
{
    public async Task Handle(UpdateCurrentCompanyCommand request, CancellationToken ct)
    {
        var membership = await tenant.RequireMembershipAsync(ct, CompanyRole.Owner);

        if (!await ctx.Industries.AnyAsync(i => i.Id == request.IndustryId, ct))
            throw new MarketNotFoundException($"Djelatnost (ID={request.IndustryId}) nije pronađena.");

        if (!await ctx.Cities.AnyAsync(c => c.Id == request.CityId, ct))
            throw new MarketNotFoundException($"Grad (ID={request.CityId}) nije pronađen.");

        var company = await ctx.Companies.FirstAsync(c => c.Id == membership.CompanyId, ct);

        company.Name = request.Name.Trim();
        company.IndustryId = request.IndustryId;
        company.EmployeeCount = request.EmployeeCount;
        company.FoundedYear = request.FoundedYear;
        company.CityId = request.CityId;
        company.Address = request.Address.Trim();
        company.Email = request.Email.Trim().ToLowerInvariant();
        company.Phone = request.Phone.TrimToNull();
        company.Website = request.Website.TrimToNull();
        company.Description = request.Description.TrimToNull();
        company.Mission = request.Mission.TrimToNull();
        company.Vision = request.Vision.TrimToNull();

        await ctx.SaveChangesAsync(ct);
    }
}
