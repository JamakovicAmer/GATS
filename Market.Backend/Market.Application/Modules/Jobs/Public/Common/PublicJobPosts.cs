using Market.Application.Modules.Licensing.Common;
using Market.Domain.Entities.Jobs;

namespace Market.Application.Modules.Jobs.Public.Common;

/// <summary>
/// Job posts that anyone can see and apply to. One rule for every public query (detail, search, application):
/// <list type="bullet">
/// <item>the post is published and the application deadline has not passed,</item>
/// <item>the company is active,</item>
/// <item>the company has a valid license; when it expires, its posts disappear from the public pages
/// (they stay Published for the company, so a renewed license shows them again).</item>
/// </list>
/// Public queries have no current company, so the tenant filter is switched off here on purpose;
/// the soft delete filter stays on.
/// </summary>
public static class PublicJobPosts
{
    public static IQueryable<JobPostEntity> Visible(IAppDbContext ctx, DateTime nowUtc)
    {
        var validLicenses = ctx.CompanyLicenses
            .IgnoreQueryFilters([QueryFilters.Tenant])
            .ValidAt(nowUtc);

        return ctx.JobPosts
            .IgnoreQueryFilters([QueryFilters.Tenant])
            .Where(p => p.Status == JobPostStatus.Published
                        && p.ApplicationDeadlineUtc >= nowUtc
                        && p.Company!.IsActive
                        && !p.Company.IsDeleted
                        && validLicenses.Any(l => l.CompanyId == p.CompanyId));
    }
}
