using Market.Domain.Entities.Lookups;

namespace Market.Infrastructure.Database.Configurations.Lookups;

public sealed class CityConfiguration : LookupEntityConfiguration<CityEntity>
{
    protected override string TableName => "Cities";

    public override void Configure(EntityTypeBuilder<CityEntity> builder)
    {
        base.Configure(builder);

        builder
            .Property(x => x.CountryCode)
            .IsRequired()
            .HasMaxLength(CityEntity.CountryCodeLength)
            .IsFixedLength();
    }

    /// <summary>
    /// Two countries can have a city with the same name, so the name is unique per country.
    /// </summary>
    protected override void ConfigureUniqueName(EntityTypeBuilder<CityEntity> builder)
    {
        builder
            .HasIndex(x => new { x.CountryCode, x.Name })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}
