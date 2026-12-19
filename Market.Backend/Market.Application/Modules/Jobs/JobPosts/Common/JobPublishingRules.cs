using Market.Application.Modules.Licensing.Common;
using Market.Domain.Entities.Jobs;

namespace Market.Application.Modules.Jobs.JobPosts.Common;

/// <summary>
/// License rules for publishing (Flow 2): a company publishes only with a valid license and only up to
/// the number of published posts its plan allows. Closed and archived posts do not count.
/// </summary>
public static class JobPublishingRules
{
    public sealed record PublishingState(
        bool HasValidLicense,
        string? PlanName,
        DateTime? LicenseEndsAtUtc,
        int? MaxActiveJobPosts,
        int PublishedCount)
    {
        /// <summary>null limit = unlimited plan</summary>
        public bool LimitReached => MaxActiveJobPosts is not null && PublishedCount >= MaxActiveJobPosts;

        public bool CanPublish => HasValidLicense && !LimitReached;
    }

    /// <summary>License and usage of the active company (the tenant filter limits both queries to it).</summary>
    public static async Task<PublishingState> GetStateAsync(IAppDbContext ctx, DateTime nowUtc, CancellationToken ct)
    {
        // a company can hold a license bought in advance; the one that ends last is the one shown
        var license = await ctx.CompanyLicenses
            .AsNoTracking()
            .ValidAt(nowUtc)
            .OrderByDescending(l => l.EndsAtUtc)
            .Select(l => new { l.PlanName, l.EndsAtUtc, l.MaxActiveJobPosts })
            .FirstOrDefaultAsync(ct);

        var published = await ctx.JobPosts.CountAsync(p => p.Status == JobPostStatus.Published, ct);

        return license is null
            ? new PublishingState(false, null, null, null, published)
            : new PublishingState(true, license.PlanName, license.EndsAtUtc, license.MaxActiveJobPosts, published);
    }

    /// <summary>No valid license, or the plan limit is reached → 409 with the reason.</summary>
    public static void EnsureCanPublish(PublishingState state)
    {
        if (!state.HasValidLicense)
            throw new MarketBusinessRuleException(
                "license.required",
                "Firma nema važeću licencu. Aktivirajte ili kupite plan pa objavite oglas.");

        if (state.LimitReached)
            throw new MarketBusinessRuleException(
                "license.limit_reached",
                $"Plan {state.PlanName} dozvoljava najviše {state.MaxActiveJobPosts} objavljenih oglasa. " +
                "Zatvorite neki oglas ili pređite na veći plan.");
    }
}
