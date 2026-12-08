namespace Market.Application.Modules.Licensing.LicensePlans.Queries.List;

public sealed class ListLicensePlansQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListLicensePlansQuery, PageResult<ListLicensePlansQueryDto>>
{
    public async Task<PageResult<ListLicensePlansQueryDto>> Handle(ListLicensePlansQuery request, CancellationToken ct)
    {
        var q = ctx.LicensePlans.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            q = q.Where(p => p.Name.ToLower().Contains(search));
        }

        if (request.IsActive is not null)
            q = q.Where(p => p.IsActive == request.IsActive);

        if (request.IsFree is not null)
            q = q.Where(p => p.IsFree == request.IsFree);

        // ThenBy(Id) keeps the order stable for paging when SortOrder values repeat
        var projected = q
            .OrderBy(p => p.SortOrder)
            .ThenBy(p => p.Id)
            .Select(p => new ListLicensePlansQueryDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                PriceCurrencyCode = p.PriceCurrency!.Code,
                DurationDays = p.DurationDays,
                MaxActiveJobPosts = p.MaxActiveJobPosts,
                IsFree = p.IsFree,
                IsActive = p.IsActive,
                SortOrder = p.SortOrder
            });

        return await PageResult<ListLicensePlansQueryDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}
