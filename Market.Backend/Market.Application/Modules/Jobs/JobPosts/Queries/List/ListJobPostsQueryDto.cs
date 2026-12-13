using Market.Domain.Entities.Jobs;

namespace Market.Application.Modules.Jobs.JobPosts.Queries.List;

public sealed class ListJobPostsQueryDto
{
    public required int Id { get; init; }
    public required string Title { get; init; }
    public required JobPostStatus Status { get; init; }
    public required string CityName { get; init; }
    public required string JobCategoryName { get; init; }
    public required string EmploymentTypeName { get; init; }
    public decimal? SalaryMin { get; init; }
    public decimal? SalaryMax { get; init; }
    public required string SalaryCurrencyCode { get; init; }
    public required int OpenPositions { get; init; }
    public required DateTime ApplicationDeadlineUtc { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public required string CreatedBy { get; init; }
}
