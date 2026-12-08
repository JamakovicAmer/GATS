namespace Market.Application.Modules.Licensing.LicensePlans.Queries.GetById;

public sealed class GetLicensePlanByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetLicensePlanByIdQuery, GetLicensePlanByIdQueryDto>
{
    public async Task<GetLicensePlanByIdQueryDto> Handle(GetLicensePlanByIdQuery request, CancellationToken ct)
    {
        return await ctx.LicensePlans
            .AsNoTracking()
            .Where(p => p.Id == request.Id)
            .Select(p => new GetLicensePlanByIdQueryDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                PriceCurrencyId = p.PriceCurrencyId,
                PriceCurrencyCode = p.PriceCurrency!.Code,
                DurationDays = p.DurationDays,
                MaxActiveJobPosts = p.MaxActiveJobPosts,
                IsFree = p.IsFree,
                IsActive = p.IsActive,
                SortOrder = p.SortOrder
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException($"Plan (ID={request.Id}) nije pronađen.");
    }
}
