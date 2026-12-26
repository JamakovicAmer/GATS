using Market.Domain.Entities.Applications;

namespace Market.Infrastructure.Database.Configurations.Applications;

public sealed class ApplicationRatingConfiguration : IEntityTypeConfiguration<ApplicationRatingEntity>
{
    public void Configure(EntityTypeBuilder<ApplicationRatingEntity> builder)
    {
        builder.ToTable("ApplicationRatings", t => t.HasCheckConstraint(
            "CK_ApplicationRatings_Score",
            $"[Score] BETWEEN {ApplicationRatingEntity.Constraints.MinScore} AND {ApplicationRatingEntity.Constraints.MaxScore}"));

        // one rating per member and application; a new score updates the row
        builder
            .HasIndex(x => new { x.ApplicationId, x.RatedByUserId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Application).WithMany().HasForeignKey(x => x.ApplicationId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.RatedByUser).WithMany().HasForeignKey(x => x.RatedByUserId).OnDelete(DeleteBehavior.Restrict);
    }
}
