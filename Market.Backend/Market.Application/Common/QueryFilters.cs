namespace Market.Application.Common;

/// <summary>
/// Names of the global query filters (EF Core named filters), so a query can switch off only one of them:
/// <c>ctx.CompanyMembers.IgnoreQueryFilters([QueryFilters.Tenant])</c> still hides deleted rows.
/// <c>IgnoreQueryFilters()</c> without names switches off all of them.
/// </summary>
public static class QueryFilters
{
    /// <summary>Hides soft-deleted rows (<c>IsDeleted = true</c>) of every entity.</summary>
    public const string SoftDelete = "SoftDelete";

    /// <summary>
    /// Shows only rows of the current company (ITenantEntity). Switched off only in queries that work across
    /// companies on purpose: public pages, the user's own memberships, the membership check itself.
    /// </summary>
    public const string Tenant = "Tenant";
}
