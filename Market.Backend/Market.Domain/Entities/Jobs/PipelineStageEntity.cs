using Market.Domain.Common;
using Market.Domain.Entities.Companies;

namespace Market.Domain.Entities.Jobs;

/// <summary>
/// One column of the hiring pipeline (Kanban) of a job post.
/// Order: Applied first, then the custom stages, then Hired and Rejected.
/// </summary>
public class PipelineStageEntity : BaseEntity, ITenantEntity
{
    public int CompanyId { get; set; }
    public CompanyEntity? Company { get; set; }

    public int JobPostId { get; set; }
    public JobPostEntity? JobPost { get; set; }

    /// <summary>Custom stages: the name the company chose. System stages: an English name; the UI translates them by type.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Position on the board, from 1 without gaps.</summary>
    public int SortOrder { get; set; }

    public PipelineStageType StageType { get; set; } = PipelineStageType.Custom;

    public bool IsSystem => StageType != PipelineStageType.Custom;

    /// <summary>The three system stages of a new job post, in board order.</summary>
    public static List<PipelineStageEntity> CreateSystemStages(int companyId) =>
    [
        new() { CompanyId = companyId, Name = "Applied", StageType = PipelineStageType.Applied, SortOrder = 1 },
        new() { CompanyId = companyId, Name = "Hired", StageType = PipelineStageType.Hired, SortOrder = 2 },
        new() { CompanyId = companyId, Name = "Rejected", StageType = PipelineStageType.Rejected, SortOrder = 3 }
    ];

    public static class Constraints
    {
        public const int NameMaxLength = 100;
        /// <summary>A board with more columns is hard to use.</summary>
        public const int MaxCustomStages = 10;
    }
}
