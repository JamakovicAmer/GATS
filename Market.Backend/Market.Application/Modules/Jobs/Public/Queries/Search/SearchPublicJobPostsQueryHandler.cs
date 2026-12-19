using System.Linq.Expressions;
using Market.Application.Modules.Jobs.Public.Common;
using Market.Domain.Entities.Jobs;

namespace Market.Application.Modules.Jobs.Public.Queries.Search;

public sealed class SearchPublicJobPostsQueryHandler(IAppDbContext ctx, ICurrencyConverter converter, TimeProvider time)
    : IRequestHandler<SearchPublicJobPostsQuery, PageResult<SearchPublicJobPostsQueryDto>>
{
    public async Task<PageResult<SearchPublicJobPostsQueryDto>> Handle(SearchPublicJobPostsQuery request, CancellationToken ct)
    {
        var nowUtc = time.GetUtcNow().UtcDateTime;
        var q = PublicJobPosts.Visible(ctx, nowUtc).AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            q = q.Where(p => p.Title.ToLower().Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(request.Company))
        {
            var company = request.Company.Trim().ToLower();
            q = q.Where(p => p.Company!.Name.ToLower().Contains(company));
        }

        if (request.CityId is not null)
            q = q.Where(p => p.CityId == request.CityId);

        if (request.EmploymentTypeId is not null)
            q = q.Where(p => p.EmploymentTypeId == request.EmploymentTypeId);

        if (request.MinSalary is not null)
            q = q.Where(await MinSalaryFilterAsync(request.MinSalary.Value, nowUtc, ct));

        var projected = q
            .OrderByDescending(p => p.PublishedAtUtc)
            .ThenByDescending(p => p.Id)
            .Select(p => new SearchPublicJobPostsQueryDto
            {
                Token = p.PublicToken,
                Title = p.Title,
                CompanyName = p.Company!.Name,
                CompanyLogoUrl = p.Company.LogoUrl,
                CityName = p.City!.Name,
                EmploymentTypeName = p.EmploymentType!.Name,
                WorkModeName = p.WorkMode!.Name,
                SeniorityLevelName = p.SeniorityLevel!.Name,
                SalaryMin = p.IsSalaryPublic ? p.SalaryMin : null,
                SalaryMax = p.IsSalaryPublic ? p.SalaryMax : null,
                SalaryCurrencyCode = p.IsSalaryPublic && (p.SalaryMin != null || p.SalaryMax != null)
                    ? p.SalaryCurrency!.Code
                    : null,
                ApplicationDeadlineUtc = p.ApplicationDeadlineUtc,
                PublishedAtUtc = p.PublishedAtUtc!.Value
            });

        return await PageResult<SearchPublicJobPostsQueryDto>.FromQueryableAsync(projected, request.Paging, ct);
    }

    /// <summary>
    /// Posts are in different currencies, so the wanted minimum (in KM) is converted once into every enabled
    /// currency with the starter converter, and the query compares each post with the amount in its own currency:
    /// <c>(currency = EUR AND top ≥ minimum in EUR) OR (currency = USD AND top ≥ minimum in USD) OR ...</c>
    /// This keeps the filter in SQL, so paging still works on the database.
    /// </summary>
    private async Task<Expression<Func<JobPostEntity, bool>>> MinSalaryFilterAsync(
        decimal minSalaryKm, DateTime nowUtc, CancellationToken ct)
    {
        var currencies = await ctx.Currencies
            .AsNoTracking()
            .Where(c => c.IsEnabled)
            .Select(c => new { c.Id, c.Code })
            .ToListAsync(ct);

        var post = Expression.Parameter(typeof(JobPostEntity), "p");
        // top of the range, or the only amount that is set
        var top = Expression.Coalesce(
            Expression.Property(post, nameof(JobPostEntity.SalaryMax)),
            Expression.Property(post, nameof(JobPostEntity.SalaryMin)));
        Expression body = Expression.Constant(false);

        foreach (var currency in currencies)
        {
            var minimum = (await converter.ConvertAsync(minSalaryKm, "BAM", currency.Code, nowUtc, ct)).ConvertedAmount;

            var sameCurrency = Expression.Equal(
                Expression.Property(post, nameof(JobPostEntity.SalaryCurrencyId)),
                Expression.Constant(currency.Id));
            var highEnough = Expression.GreaterThanOrEqual(top, Expression.Constant((decimal?)minimum, typeof(decimal?)));

            body = Expression.OrElse(body, Expression.AndAlso(sameCurrency, highEnough));
        }

        var isPublic = Expression.Property(post, nameof(JobPostEntity.IsSalaryPublic));
        return Expression.Lambda<Func<JobPostEntity, bool>>(Expression.AndAlso(isPublic, body), post);
    }
}
