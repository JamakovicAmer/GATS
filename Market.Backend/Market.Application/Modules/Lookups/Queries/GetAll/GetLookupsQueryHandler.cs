using Market.Domain.Entities.Lookups;

namespace Market.Application.Modules.Lookups.Queries.GetAll;

public sealed class GetLookupsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetLookupsQuery, GetLookupsQueryDto>
{
    public async Task<GetLookupsQueryDto> Handle(GetLookupsQuery request, CancellationToken ct)
    {
        // The queries run one after another: a DbContext does not support parallel queries.
        var cities = await ctx.Cities
            .AsNoTracking()
            .OrderBy(c => c.CountryCode)
            .ThenBy(c => c.Name)
            .Select(c => new CityLookupDto { Id = c.Id, Name = c.Name, CountryCode = c.CountryCode })
            .ToListAsync(ct);

        var seniorityLevels = await ctx.SeniorityLevels
            .AsNoTracking()
            .OrderBy(s => s.SortOrder)
            .Select(s => new LookupItemDto { Id = s.Id, Name = s.Name })
            .ToListAsync(ct);

        return new GetLookupsQueryDto
        {
            Cities = cities,
            Industries = await ListByNameAsync(ctx.Industries, ct),
            JobCategories = await ListByNameAsync(ctx.JobCategories, ct),
            EmploymentTypes = await ListByIdAsync(ctx.EmploymentTypes, ct),
            SeniorityLevels = seniorityLevels,
            WorkModes = await ListByIdAsync(ctx.WorkModes, ct)
        };
    }

    private static Task<List<LookupItemDto>> ListByNameAsync<TEntity>(IQueryable<TEntity> source, CancellationToken ct)
        where TEntity : LookupEntity
    {
        return source
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new LookupItemDto { Id = x.Id, Name = x.Name })
            .ToListAsync(ct);
    }

    /// <summary>
    /// For short lists with a natural order (e.g. On-site, Hybrid, Remote), where alphabetical order would look random.
    /// </summary>
    private static Task<List<LookupItemDto>> ListByIdAsync<TEntity>(IQueryable<TEntity> source, CancellationToken ct)
        where TEntity : LookupEntity
    {
        return source
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .Select(x => new LookupItemDto { Id = x.Id, Name = x.Name })
            .ToListAsync(ct);
    }
}
