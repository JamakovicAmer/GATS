
namespace Market.Infrastructure.Database.Configurations.Companies;

public sealed class CompanyConfiguration : IEntityTypeConfiguration<CompanyEntity>
{
    public void Configure(EntityTypeBuilder<CompanyEntity> builder)
    {
        builder
            .ToTable("Companies");

        builder
            .Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(CompanyEntity.Constraints.NameMaxLength);

        builder
            .Property(x => x.Slug)
            .IsRequired()
            .HasMaxLength(CompanyEntity.Constraints.SlugMaxLength);

        // The slug is part of public links, so it must be unique. Not filtered by IsDeleted:
        // an old link must never start pointing to another company.
        builder
            .HasIndex(x => x.Slug)
            .IsUnique();

        builder.Property(x => x.Description).HasMaxLength(CompanyEntity.Constraints.DescriptionMaxLength);
        builder.Property(x => x.Mission).HasMaxLength(CompanyEntity.Constraints.MissionMaxLength);
        builder.Property(x => x.Vision).HasMaxLength(CompanyEntity.Constraints.VisionMaxLength);
        builder.Property(x => x.Website).HasMaxLength(CompanyEntity.Constraints.WebsiteMaxLength);

        builder
            .Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(CompanyEntity.Constraints.EmailMaxLength);

        builder.Property(x => x.Phone).HasMaxLength(CompanyEntity.Constraints.PhoneMaxLength);

        builder
            .Property(x => x.Address)
            .IsRequired()
            .HasMaxLength(CompanyEntity.Constraints.AddressMaxLength);

        builder.Property(x => x.LogoUrl).HasMaxLength(CompanyEntity.Constraints.ImageUrlMaxLength);
        builder.Property(x => x.CoverImageUrl).HasMaxLength(CompanyEntity.Constraints.ImageUrlMaxLength);
        builder.Property(x => x.LinkedInUrl).HasMaxLength(CompanyEntity.Constraints.SocialUrlMaxLength);
        builder.Property(x => x.FacebookUrl).HasMaxLength(CompanyEntity.Constraints.SocialUrlMaxLength);
        builder.Property(x => x.InstagramUrl).HasMaxLength(CompanyEntity.Constraints.SocialUrlMaxLength);

        // Lookups are never deleted while companies use them.
        builder
            .HasOne(x => x.Industry)
            .WithMany()
            .HasForeignKey(x => x.IndustryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.City)
            .WithMany()
            .HasForeignKey(x => x.CityId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
