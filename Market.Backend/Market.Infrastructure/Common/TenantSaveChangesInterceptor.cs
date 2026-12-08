using Market.Domain.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Market.Infrastructure.Common;

/// <summary>
/// Last guard for multi-tenant writes, before anything is sent to the database:
/// <list type="bullet">
/// <item>a new tenant row without a company gets the current company,</item>
/// <item>a row of another company is never inserted, changed or deleted in a company request,</item>
/// <item>the company of an existing row is never changed.</item>
/// </list>
/// Without a current company (registration, public pages, seeding) rows must name their company themselves.
/// A violation is a programming error, so it ends with <see cref="InvalidOperationException"/> (HTTP 500).
/// </summary>
public sealed class TenantSaveChangesInterceptor(TenantContext tenant) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Apply(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        Apply(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void Apply(DbContext? context)
    {
        if (context is null)
            return;

        var currentCompanyId = tenant.CompanyId;

        foreach (var entry in context.ChangeTracker.Entries<ITenantEntity>())
        {
            var companyId = entry.Property(e => e.CompanyId);

            switch (entry.State)
            {
                case EntityState.Added:
                    // A company set through a navigation (e.g. company.Members.Add) still has a temporary key
                    if (companyId.IsTemporary || currentCompanyId is null)
                        break;

                    if (entry.Entity.CompanyId == 0)
                        entry.Entity.CompanyId = currentCompanyId.Value;
                    else if (entry.Entity.CompanyId != currentCompanyId)
                        throw Violation(entry.Metadata.ClrType.Name, "insert");
                    break;

                case EntityState.Modified:
                case EntityState.Deleted:
                    if (companyId.IsModified && !Equals(companyId.OriginalValue, companyId.CurrentValue))
                        throw new InvalidOperationException(
                            $"{entry.Metadata.ClrType.Name}: a row cannot be moved to another company.");

                    if (currentCompanyId is not null && entry.Entity.CompanyId != currentCompanyId)
                        throw Violation(entry.Metadata.ClrType.Name, "change");
                    break;
            }
        }
    }

    private static InvalidOperationException Violation(string entity, string action) =>
        new($"{entity}: cannot {action} a row of another company.");
}
