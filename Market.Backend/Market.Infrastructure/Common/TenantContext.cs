namespace Market.Infrastructure.Common;

/// <summary>
/// The company whose data the current request may see and change (scoped: one per request).
/// Set only by <see cref="CurrentTenantService"/> after the membership has been confirmed in the database,
/// and read by the global query filter and <see cref="TenantSaveChangesInterceptor"/>.
/// While it is not set, tenant data is not visible at all ("fail closed").
/// </summary>
public sealed class TenantContext
{
    public int? CompanyId { get; private set; }

    public void Set(int companyId) => CompanyId = companyId;
}
