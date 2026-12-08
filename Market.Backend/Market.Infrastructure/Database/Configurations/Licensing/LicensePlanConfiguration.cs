using Market.Domain.Entities.Licensing;

namespace Market.Infrastructure.Database.Configurations.Licensing;

public sealed class LicensePlanConfiguration : IEntityTypeConfiguration<LicensePlanEntity>
{
    public void Configure(EntityTypeBuilder<LicensePlanEntity> builder)
    {
        builder.ToTable("LicensePlans");

        builder
            .Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(LicensePlanEntity.Constraints.NameMaxLength);

        // The handlers return 409 for a taken name first; the index is the last guard
        builder
            .HasIndex(x => x.Name)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder
            .Property(x => x.Description)
            .HasMaxLength(LicensePlanEntity.Constraints.DescriptionMaxLength);

        // decimal(18,2) comes from the convention in DatabaseConfiguration

        builder
            .HasOne(x => x.PriceCurrency)
            .WithMany()
            .HasForeignKey(x => x.PriceCurrencyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
