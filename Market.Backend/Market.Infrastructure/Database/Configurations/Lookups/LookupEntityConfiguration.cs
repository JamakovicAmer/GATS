using Market.Domain.Entities.Lookups;

namespace Market.Infrastructure.Database.Configurations.Lookups;

/// <summary>
/// Shared configuration of a lookup table: table name, required name with a maximum length
/// and a unique name among non-deleted rows. Each lookup has its own small configuration that sets only what differs.
/// </summary>
public abstract class LookupEntityConfiguration<TEntity> : IEntityTypeConfiguration<TEntity>
    where TEntity : LookupEntity
{
    protected abstract string TableName { get; }

    protected virtual int NameMaxLength => LookupEntity.Constraints.NameMaxLength;

    public virtual void Configure(EntityTypeBuilder<TEntity> builder)
    {
        builder
            .ToTable(TableName);

        builder
            .Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(NameMaxLength);

        ConfigureUniqueName(builder);
    }

    /// <summary>
    /// Unique name among non-deleted rows (soft delete keeps the row).
    /// </summary>
    protected virtual void ConfigureUniqueName(EntityTypeBuilder<TEntity> builder)
    {
        builder
            .HasIndex(x => x.Name)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}
