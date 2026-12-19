using Market.Domain.Entities.Applications;

namespace Market.Infrastructure.Database.Configurations.Applications;

public sealed class ApplicationConfiguration : IEntityTypeConfiguration<ApplicationEntity>
{
    public void Configure(EntityTypeBuilder<ApplicationEntity> builder)
    {
        builder.ToTable("Applications");

        builder.Property(x => x.CoverLetter).IsRequired().HasMaxLength(ApplicationEntity.Constraints.CoverLetterMaxLength);
        builder.Property(x => x.CvFilePath).IsRequired().HasMaxLength(ApplicationEntity.Constraints.CvFilePathMaxLength);
        builder.Property(x => x.CvFileName).IsRequired().HasMaxLength(ApplicationEntity.Constraints.CvFileNameMaxLength);

        // a person applies to the same post only once (the handler checks first; this catches two requests at once)
        builder
            .HasIndex(x => new { x.JobPostId, x.ApplicantId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0 AND [JobPostId] IS NOT NULL");

        // decimal(18,2) for the salary comes from the convention in DatabaseConfiguration

        builder.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder
            .HasOne(x => x.Applicant)
            .WithMany(a => a.Applications)
            .HasForeignKey(x => x.ApplicantId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.JobPost).WithMany().HasForeignKey(x => x.JobPostId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.CurrentStage).WithMany().HasForeignKey(x => x.CurrentStageId).OnDelete(DeleteBehavior.Restrict);
        builder
            .HasOne(x => x.DesiredSalaryCurrency)
            .WithMany()
            .HasForeignKey(x => x.DesiredSalaryCurrencyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
