namespace Market.Application.Modules.Licensing.LicensePlans.Queries.List;

/// <summary>
/// License plans for the administration, ordered by SortOrder.
/// </summary>
public sealed class ListLicensePlansQuery : BasePagedQuery<ListLicensePlansQueryDto>
{
    /// <summary>Search by name (contains, case-insensitive). (optional)</summary>
    public string? Search { get; init; }

    /// <summary>Only active (true) or only inactive (false) plans. (optional)</summary>
    public bool? IsActive { get; init; }

    /// <summary>Only free (true) or only paid (false) plans. (optional)</summary>
    public bool? IsFree { get; init; }
}
