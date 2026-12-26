using Market.Domain.Common;
using Market.Domain.Entities.Companies;
using Market.Domain.Entities.Identity;
using Market.Domain.Entities.Jobs;

namespace Market.Domain.Entities.Applications;

/// <summary>
/// One change of the stage of an application: who moved it, when, and from which stage to which.
/// The first row of every application has no <see cref="FromStageId"/> and no user: the applicant applied.
/// </summary>
public class ApplicationStageHistoryEntity : BaseEntity, ITenantEntity
{
    public int CompanyId { get; set; }
    public CompanyEntity? Company { get; set; }

    public int ApplicationId { get; set; }
    public ApplicationEntity? Application { get; set; }

    public int? FromStageId { get; set; }
    public PipelineStageEntity? FromStage { get; set; }

    public int ToStageId { get; set; }
    public PipelineStageEntity? ToStage { get; set; }

    /// <summary>null when the change was not made by a team member (the application itself).</summary>
    public int? ChangedByUserId { get; set; }
    public MarketUserEntity? ChangedByUser { get; set; }

    public DateTime ChangedAtUtc { get; set; }
}
