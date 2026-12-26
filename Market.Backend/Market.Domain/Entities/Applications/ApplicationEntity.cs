using Market.Domain.Common;
using Market.Domain.Entities.Companies;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Jobs;

namespace Market.Domain.Entities.Applications;

/// <summary>
/// An application of an applicant to a job post. It starts in the Applied stage of the post's pipeline.
/// The CV is stored outside the public web folder and is downloaded only by company members (#23).
/// </summary>
public class ApplicationEntity : BaseEntity, ITenantEntity
{
    public int CompanyId { get; set; }
    public CompanyEntity? Company { get; set; }

    public int ApplicantId { get; set; }
    public ApplicantEntity? Applicant { get; set; }

    /// <summary>null is reserved for an open application without a job post (#37).</summary>
    public int? JobPostId { get; set; }
    public JobPostEntity? JobPost { get; set; }

    /// <summary>Column on the board; null only for an open application.</summary>
    public int? CurrentStageId { get; set; }
    public PipelineStageEntity? CurrentStage { get; set; }

    public string CoverLetter { get; set; } = string.Empty;

    /// <summary>Monthly salary the applicant wants, in <see cref="DesiredSalaryCurrency"/>.</summary>
    public decimal DesiredSalaryMin { get; set; }
    public decimal DesiredSalaryMax { get; set; }

    public int DesiredSalaryCurrencyId { get; set; }
    public CurrencyEntity? DesiredSalaryCurrency { get; set; }

    /// <summary>First day the applicant can start working.</summary>
    public DateOnly AvailableFrom { get; set; }

    /// <summary>Key of the file in the private storage (not a public URL).</summary>
    public string CvFilePath { get; set; } = string.Empty;

    /// <summary>Original file name, only for the download name.</summary>
    public string CvFileName { get; set; } = string.Empty;

    public long CvFileSizeBytes { get; set; }

    /// <summary>When the applicant agreed to the processing of personal data (GDPR).</summary>
    public DateTime GdprConsentAtUtc { get; set; }

    public DateTime AppliedAtUtc { get; set; }

    /// <summary>Every change of <see cref="CurrentStageId"/>, starting with the application itself (#25).</summary>
    public List<ApplicationStageHistoryEntity> StageHistory { get; set; } = [];

    public static class Constraints
    {
        public const int CoverLetterMaxLength = 4000;
        public const int CvFilePathMaxLength = 500;
        public const int CvFileNameMaxLength = 255;
        /// <summary>5 MB</summary>
        public const long MaxCvSizeBytes = 5 * 1024 * 1024;
        public const decimal MaxSalary = 1_000_000m;
        public const int SalaryDecimals = 2;
        /// <summary>The start date can be at most this many days ahead.</summary>
        public const int MaxAvailableFromDays = 365;
    }
}
