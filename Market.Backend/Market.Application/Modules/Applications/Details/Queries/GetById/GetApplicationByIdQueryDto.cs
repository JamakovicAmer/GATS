using Market.Application.Modules.Applications.Common;
using Market.Domain.Entities.Jobs;

namespace Market.Application.Modules.Applications.Details.Queries.GetById;

public sealed class GetApplicationByIdQueryDto
{
    public required int Id { get; init; }

    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required string Email { get; init; }
    public required string Phone { get; init; }
    public required string CityName { get; init; }
    public string? LinkedInUrl { get; init; }
    public string? PortfolioUrl { get; init; }

    public int? JobPostId { get; init; }
    public string? JobTitle { get; init; }

    public int? CurrentStageId { get; init; }
    public string? CurrentStageName { get; init; }
    public PipelineStageType? CurrentStageType { get; init; }

    public required string CoverLetter { get; init; }
    public required decimal DesiredSalaryMin { get; init; }
    public required decimal DesiredSalaryMax { get; init; }
    public required string DesiredSalaryCurrencyCode { get; init; }
    public required DateOnly AvailableFrom { get; init; }
    public required DateTime AppliedAtUtc { get; init; }

    /// <summary>Salary range of the job post (null ends are open; both null = the post has no salary).</summary>
    public decimal? JobSalaryMin { get; init; }
    public decimal? JobSalaryMax { get; init; }
    public string? JobSalaryCurrencyCode { get; init; }

    /// <summary>The desired salary converted to the post's currency at today's rate (null when the post has no salary).</summary>
    public decimal? DesiredSalaryMinInJobCurrency { get; set; }
    public decimal? DesiredSalaryMaxInJobCurrency { get; set; }

    public SalaryFit SalaryFit { get; set; }

    /// <summary>Original name of the CV; the file itself comes from GET /Applications/{id}/cv.</summary>
    public required string CvFileName { get; init; }
    public required long CvFileSizeBytes { get; init; }
}
