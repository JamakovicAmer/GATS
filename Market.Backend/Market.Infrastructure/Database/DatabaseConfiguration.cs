using Market.Application.Common;
using Market.Domain.Common;
using Market.Infrastructure.Database.Seeders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Linq.Expressions;

namespace Market.Infrastructure.Database;

public partial class DatabaseContext
{
    private DateTime UtcNow => _clock.GetUtcNow().UtcDateTime;

    private void ApplyAuditAndSoftDelete()
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAtUtc = UtcNow;
                    entry.Entity.ModifiedAtUtc = null; // ili = UtcNow
                    entry.Entity.IsDeleted = false;
                    break;

                case EntityState.Modified:
                    entry.Entity.ModifiedAtUtc = UtcNow;
                    break;

                case EntityState.Deleted:
                    // soft-delete: set is Modified and IsDeleted
                    entry.State = EntityState.Modified;
                    entry.Entity.IsDeleted = true;
                    entry.Entity.ModifiedAtUtc = UtcNow;
                    break;
            }
        }
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
        configurationBuilder.Properties<decimal?>().HavePrecision(18, 2);

        // SQL Server "datetime2" does not store DateTimeKind, so values come back as Unspecified
        // and are serialized to JSON without "Z". All DateTime values in this app are UTC,
        // so they are marked as UTC when read (the column type does not change).
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<DateTime?>().HaveConversion<UtcDateTimeConverter>();
    }

    /// <summary>
    /// Writes local times as UTC and marks every value read from the database as <see cref="DateTimeKind.Utc"/>.
    /// </summary>
    private sealed class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
        v => v.Kind == DateTimeKind.Local ? v.ToUniversalTime() : v,
        v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // učitaj sve konfiguracije iz Infrastructure.Database.Configurations
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DatabaseContext).Assembly);

        ApplyGlobalFilters(modelBuilder);

        StaticDataSeeder.Seed(modelBuilder); // static data
    }

    /// <summary>
    /// Named global filters (EF Core 10), so a query can switch off one of them (see QueryFilters):
    /// <list type="bullet">
    /// <item>SoftDelete on every BaseEntity: <c>e.IsDeleted == false</c>,</item>
    /// <item>Tenant on every ITenantEntity: <c>e.CompanyId == CurrentCompanyId</c>. Without a confirmed company
    /// CurrentCompanyId is null and the comparison is false, so nothing is visible ("fail closed").</item>
    /// </list>
    /// </summary>
    private void ApplyGlobalFilters(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var clrType = entityType.ClrType;
            var parameter = Expression.Parameter(clrType, "e");

            if (typeof(BaseEntity).IsAssignableFrom(clrType))
            {
                var isDeleted = Expression.Property(parameter, nameof(BaseEntity.IsDeleted));
                var notDeleted = Expression.Equal(isDeleted, Expression.Constant(false));

                modelBuilder.Entity(clrType)
                    .HasQueryFilter(QueryFilters.SoftDelete, Expression.Lambda(notDeleted, parameter));
            }

            if (typeof(ITenantEntity).IsAssignableFrom(clrType))
            {
                // (int?)e.CompanyId == this.CurrentCompanyId – "this" makes EF read the value per query
                var companyId = Expression.Convert(
                    Expression.Property(parameter, nameof(ITenantEntity.CompanyId)), typeof(int?));
                var current = Expression.Property(Expression.Constant(this), nameof(CurrentCompanyId));
                var sameCompany = Expression.Equal(companyId, current);

                modelBuilder.Entity(clrType)
                    .HasQueryFilter(QueryFilters.Tenant, Expression.Lambda(sameCompany, parameter));
            }
        }
    }

    public override int SaveChanges()
    {
        ApplyAuditAndSoftDelete();

        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
    {
        ApplyAuditAndSoftDelete();

        return base.SaveChangesAsync(cancellationToken);
    }
}