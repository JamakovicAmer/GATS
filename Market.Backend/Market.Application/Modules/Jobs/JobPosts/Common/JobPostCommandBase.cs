namespace Market.Application.Modules.Jobs.JobPosts.Common;

/// <summary>
/// Fields shared by creating and updating a job post (one validator for both).
/// </summary>
public abstract class JobPostCommandBase
{
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public int CityId { get; init; }
    public int JobCategoryId { get; init; }
    public int EmploymentTypeId { get; init; }
    public int SeniorityLevelId { get; init; }
    public int WorkModeId { get; init; }

    /// <summary>Monthly salary range; each end is optional.</summary>
    public decimal? SalaryMin { get; init; }
    public decimal? SalaryMax { get; init; }
    public int SalaryCurrencyId { get; init; }
    public bool IsSalaryGross { get; init; }
    public bool IsSalaryPublic { get; init; }

    public int OpenPositions { get; init; }

    /// <summary>Last day for applications; only the date part is used (applications close at the end of that day, UTC).</summary>
    public DateTime ApplicationDeadline { get; init; }
}
