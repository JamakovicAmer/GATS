namespace Market.Application.Modules.Jobs.Public.Queries.Search;

/// <summary>
/// Public job search (anonymous): open posts of all companies, newest first, with filters and paging.
/// </summary>
public sealed class SearchPublicJobPostsQuery : BasePagedQuery<SearchPublicJobPostsQueryDto>
{
    /// <summary>Words in the title (contains, case-insensitive).</summary>
    public string? Search { get; init; }

    public int? CityId { get; init; }

    public int? EmploymentTypeId { get; init; }

    /// <summary>Part of the company name.</summary>
    public string? Company { get; init; }

    /// <summary>
    /// Lowest monthly salary the candidate wants, in KM. A post matches when the top of its public range
    /// (or its only amount), converted to KM at the current rate, is at least this much.
    /// Posts with a hidden or missing salary are left out when this filter is used.
    /// </summary>
    public decimal? MinSalary { get; init; }
}
