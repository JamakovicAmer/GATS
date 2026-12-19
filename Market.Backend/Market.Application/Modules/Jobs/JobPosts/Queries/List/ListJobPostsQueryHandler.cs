using Market.Domain.Entities.Jobs;

namespace Market.Application.Modules.Jobs.JobPosts.Queries.List;

public sealed class ListJobPostsQueryHandler(IAppDbContext ctx, ICurrentTenantService tenant)
    : IRequestHandler<ListJobPostsQuery, PageResult<ListJobPostsQueryDto>>
{
    public async Task<PageResult<ListJobPostsQueryDto>> Handle(ListJobPostsQuery request, CancellationToken ct)
    {
        await tenant.RequireMembershipAsync(ct);

        // the tenant filter limits this to the active company
        var q = ctx.JobPosts.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            q = q.Where(p => p.Title.ToLower().Contains(search));
        }

        if (request.Status is not null)
            q = q.Where(p => p.Status == request.Status);
        else
            // archived posts are shown only when asked for explicitly
            q = q.Where(p => p.Status != JobPostStatus.Archived);

        if (request.CityId is not null)
            q = q.Where(p => p.CityId == request.CityId);

        if (request.JobCategoryId is not null)
            q = q.Where(p => p.JobCategoryId == request.JobCategoryId);

        var projected = q
            .OrderByDescending(p => p.CreatedAtUtc)
            .ThenByDescending(p => p.Id)
            .Select(p => new ListJobPostsQueryDto
            {
                Id = p.Id,
                Title = p.Title,
                Status = p.Status,
                CityName = p.City!.Name,
                JobCategoryName = p.JobCategory!.Name,
                EmploymentTypeName = p.EmploymentType!.Name,
                SalaryMin = p.SalaryMin,
                SalaryMax = p.SalaryMax,
                SalaryCurrencyCode = p.SalaryCurrency!.Code,
                OpenPositions = p.OpenPositions,
                ApplicationDeadlineUtc = p.ApplicationDeadlineUtc,
                CreatedAtUtc = p.CreatedAtUtc,
                PublishedAtUtc = p.PublishedAtUtc,
                PublicToken = p.PublicToken,
                CreatedBy = p.CreatedByUser!.Firstname + " " + p.CreatedByUser.Lastname
            });

        return await PageResult<ListJobPostsQueryDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}
