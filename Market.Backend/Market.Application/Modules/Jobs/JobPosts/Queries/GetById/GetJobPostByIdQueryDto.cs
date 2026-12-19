using Market.Domain.Entities.Jobs;

namespace Market.Application.Modules.Jobs.JobPosts.Queries.GetById;

public sealed class GetJobPostByIdQueryDto
{
    public required int Id { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required JobPostStatus Status { get; init; }
    public required int CityId { get; init; }
    public required string CityName { get; init; }
    public required int JobCategoryId { get; init; }
    public required string JobCategoryName { get; init; }
    public required int EmploymentTypeId { get; init; }
    public required string EmploymentTypeName { get; init; }
    public required int SeniorityLevelId { get; init; }
    public required string SeniorityLevelName { get; init; }
    public required int WorkModeId { get; init; }
    public required string WorkModeName { get; init; }
    public decimal? SalaryMin { get; init; }
    public decimal? SalaryMax { get; init; }
    public required int SalaryCurrencyId { get; init; }
    public required string SalaryCurrencyCode { get; init; }
    public required bool IsSalaryGross { get; init; }
    public required bool IsSalaryPublic { get; init; }
    public required int OpenPositions { get; init; }
    public required DateTime ApplicationDeadlineUtc { get; init; }
    public DateTime? PublishedAtUtc { get; init; }
    public DateTime? ClosedAtUtc { get; init; }
    /// <summary>Part of the public link (/jobs/{token}); the link works only while the post is published.</summary>
    public required Guid PublicToken { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public required string CreatedBy { get; init; }
}
