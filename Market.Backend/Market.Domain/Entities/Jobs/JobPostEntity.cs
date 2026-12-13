using Market.Domain.Common;
using Market.Domain.Entities.Companies;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Identity;
using Market.Domain.Entities.Lookups;

namespace Market.Domain.Entities.Jobs;

/// <summary>
/// A job post of a company. Candidates apply to published posts through a public link (<see cref="PublicToken"/>).
/// </summary>
public class JobPostEntity : BaseEntity, ITenantEntity
{
    public int CompanyId { get; set; }
    public CompanyEntity? Company { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int CityId { get; set; }
    public CityEntity? City { get; set; }

    public int JobCategoryId { get; set; }
    public JobCategoryEntity? JobCategory { get; set; }

    public int EmploymentTypeId { get; set; }
    public EmploymentTypeEntity? EmploymentType { get; set; }

    public int SeniorityLevelId { get; set; }
    public SeniorityLevelEntity? SeniorityLevel { get; set; }

    public int WorkModeId { get; set; }
    public WorkModeEntity? WorkMode { get; set; }

    /// <summary>Monthly salary range in <see cref="SalaryCurrency"/>; both ends are optional.</summary>
    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }

    public int SalaryCurrencyId { get; set; }
    public CurrencyEntity? SalaryCurrency { get; set; }

    /// <summary>True = the range is gross, false = net.</summary>
    public bool IsSalaryGross { get; set; }

    /// <summary>False = the range is used only inside the company (e.g. to compare desired salaries).</summary>
    public bool IsSalaryPublic { get; set; }

    /// <summary>How many people the company wants to hire for this post.</summary>
    public int OpenPositions { get; set; }

    /// <summary>Last moment for applications (end of the chosen day, UTC).</summary>
    public DateTime ApplicationDeadlineUtc { get; set; }

    public JobPostStatus Status { get; set; } = JobPostStatus.Draft;

    /// <summary>Random part of the public link; it does not reveal how many posts a company has.</summary>
    public Guid PublicToken { get; set; }

    public DateTime? PublishedAtUtc { get; set; }
    public DateTime? ClosedAtUtc { get; set; }

    public int CreatedByUserId { get; set; }
    public MarketUserEntity? CreatedByUser { get; set; }

    /// <summary>Pipeline stages of this post (the system stages are added when the post is created).</summary>
    public List<PipelineStageEntity> Stages { get; set; } = [];

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int TitleMaxLength = 200;
        public const int DescriptionMaxLength = 10_000;
        public const decimal MaxSalary = 1_000_000m;
        public const int SalaryDecimals = 2;
        public const int MinOpenPositions = 1;
        public const int MaxOpenPositions = 100;
        /// <summary>The deadline can be at most this many days ahead.</summary>
        public const int MaxDeadlineDays = 365;
    }
}
