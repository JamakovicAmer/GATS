using Market.Domain.Entities.Jobs;

namespace Market.Application.Modules.Jobs.JobPosts.Queries.List;

/// <summary>
/// Job posts of the active company (every member), newest first.
/// </summary>
public sealed class ListJobPostsQuery : BasePagedQuery<ListJobPostsQueryDto>
{
    /// <summary>Search by title (contains, case-insensitive). (optional)</summary>
    public string? Search { get; init; }

    /// <summary>null = every status except Archived</summary>
    public JobPostStatus? Status { get; init; }

    public int? CityId { get; init; }

    public int? JobCategoryId { get; init; }
}
