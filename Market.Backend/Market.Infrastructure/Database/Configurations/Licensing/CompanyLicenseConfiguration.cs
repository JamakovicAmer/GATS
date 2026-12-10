using Market.Domain.Entities.Licensing;

namespace Market.Infrastructure.Database.Configurations.Licensing;

public sealed class CompanyLicenseConfiguration : IEntityTypeConfiguration<CompanyLicenseEntity>
{
    public void Configure(EntityTypeBuilder<CompanyLicenseEntity> builder)
    {
        builder.ToTable("CompanyLicenses");

        builder
            .Property(x => x.PlanName)
            .IsRequired()
            .HasMaxLength(LicensePlanEntity.Constraints.NameMaxLength);

        builder
            .Property(x => x.Status)
            .HasConversion<int>();

        // "the valid license of a company" is looked up by company, status and end date
        builder.HasIndex(x => new { x.CompanyId, x.Status, x.EndsAtUtc });

        // the free plan only once per company (the handler returns 409 first; this is the last guard)
        builder
            .HasIndex(x => x.CompanyId)
            .IsUnique()
            .HasFilter("[IsFree] = 1 AND [IsDeleted] = 0")
            .HasDatabaseName("IX_CompanyLicenses_CompanyId_Free");

        builder
            .HasOne(x => x.Company)
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.LicensePlan)
            .WithMany()
            .HasForeignKey(x => x.LicensePlanId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.PlanCurrency)
            .WithMany()
            .HasForeignKey(x => x.PlanCurrencyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
