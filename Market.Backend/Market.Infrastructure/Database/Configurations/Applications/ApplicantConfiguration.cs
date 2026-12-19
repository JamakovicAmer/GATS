using Market.Domain.Entities.Applications;

namespace Market.Infrastructure.Database.Configurations.Applications;

public sealed class ApplicantConfiguration : IEntityTypeConfiguration<ApplicantEntity>
{
    public void Configure(EntityTypeBuilder<ApplicantEntity> builder)
    {
        builder.ToTable("Applicants");

        builder.Property(x => x.FirstName).IsRequired().HasMaxLength(ApplicantEntity.Constraints.NameMaxLength);
        builder.Property(x => x.LastName).IsRequired().HasMaxLength(ApplicantEntity.Constraints.NameMaxLength);
        builder.Property(x => x.Email).IsRequired().HasMaxLength(ApplicantEntity.Constraints.EmailMaxLength);
        builder.Property(x => x.Phone).IsRequired().HasMaxLength(ApplicantEntity.Constraints.PhoneMaxLength);
        builder.Property(x => x.LinkedInUrl).HasMaxLength(ApplicantEntity.Constraints.UrlMaxLength);
        builder.Property(x => x.PortfolioUrl).HasMaxLength(ApplicantEntity.Constraints.UrlMaxLength);

        // one applicant per email inside a company (deleted rows do not block a new one)
        builder
            .HasIndex(x => new { x.CompanyId, x.Email })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.City).WithMany().HasForeignKey(x => x.CityId).OnDelete(DeleteBehavior.Restrict);
    }
}
