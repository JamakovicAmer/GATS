namespace Market.Application.Modules.Companies.Dashboard.Queries.Get;

/// <summary>Key numbers of the active company for its home page (every member).</summary>
public sealed class GetCompanyDashboardQuery : IRequest<GetCompanyDashboardQueryDto>;

public sealed class GetCompanyDashboardQueryDto
{
    /// <summary>Published job posts.</summary>
    public required int OpenJobPosts { get; init; }

    /// <summary>Applications received in the last 7 days (all posts).</summary>
    public required int NewApplicationsLast7Days { get; init; }

    /// <summary>Average days from applying to hiring, one decimal; null when nobody was hired yet.</summary>
    public required decimal? AverageDaysToHire { get; init; }

    /// <summary>Applications by the kind of their current stage (all custom stages together).</summary>
    public required int AppliedCount { get; init; }
    public required int CustomStagesCount { get; init; }
    public required int HiredCount { get; init; }
    public required int RejectedCount { get; init; }

    /// <summary>Valid license; null plan = the company has no valid license.</summary>
    public string? LicensePlanName { get; init; }
    public DateTime? LicenseEndsAtUtc { get; init; }
}
