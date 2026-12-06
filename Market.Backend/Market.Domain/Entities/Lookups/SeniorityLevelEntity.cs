namespace Market.Domain.Entities.Lookups;

/// <summary>
/// Required seniority of a job post, e.g. "Junior".
/// </summary>
public class SeniorityLevelEntity : LookupEntity
{
    /// <summary>
    /// Position in lists (from the least to the most senior level), because alphabetical order makes no sense here.
    /// </summary>
    public int SortOrder { get; set; }
}
