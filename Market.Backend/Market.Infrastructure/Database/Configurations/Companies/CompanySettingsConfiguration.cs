using Market.Domain.Entities.Companies;

namespace Market.Infrastructure.Database.Configurations.Companies;

public sealed class CompanySettingsConfiguration : IEntityTypeConfiguration<CompanySettingsEntity>
{
    public void Configure(EntityTypeBuilder<CompanySettingsEntity> builder)
    {
        builder.ToTable("CompanySettings");

        // one settings row per company
        builder.HasIndex(x => x.CompanyId).IsUnique().HasFilter("[IsDeleted] = 0");

        var max = CompanySettingsEntity.Constraints.EmailTemplateMaxLength;
        builder.Property(x => x.ApplicationReceivedEmailTemplate).IsRequired().HasMaxLength(max);
        builder.Property(x => x.HiredEmailTemplate).IsRequired().HasMaxLength(max);
        builder.Property(x => x.RejectedEmailTemplate).IsRequired().HasMaxLength(max);

        builder.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.DefaultCurrency).WithMany().HasForeignKey(x => x.DefaultCurrencyId).OnDelete(DeleteBehavior.Restrict);
    }
}
