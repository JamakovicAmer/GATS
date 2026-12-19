namespace Market.Application.Modules.Jobs.JobPosts.Queries.PublishingStatus;

public sealed class GetPublishingStatusQueryDto
{
    public required bool HasValidLicense { get; init; }
    public string? PlanName { get; init; }
    public DateTime? LicenseEndsAtUtc { get; init; }
    /// <summary>null = unlimited (or no license)</summary>
    public int? MaxActiveJobPosts { get; init; }
    public required int PublishedCount { get; init; }
    public required bool CanPublish { get; init; }
}
