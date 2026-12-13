using Market.Domain.Entities.Jobs;

namespace Market.Infrastructure.Database.Configurations.Jobs;

public sealed class JobPostConfiguration : IEntityTypeConfiguration<JobPostEntity>
{
    public void Configure(EntityTypeBuilder<JobPostEntity> builder)
    {
        builder.ToTable("JobPosts");

        builder
            .Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(JobPostEntity.Constraints.TitleMaxLength);

        builder
            .Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(JobPostEntity.Constraints.DescriptionMaxLength);

        builder
            .Property(x => x.Status)
            .HasConversion<int>();

        builder
            .HasIndex(x => x.PublicToken)
            .IsUnique();

        // the company list is filtered by status and sorted by date
        builder.HasIndex(x => new { x.CompanyId, x.Status, x.CreatedAtUtc });

        // decimal(18,2) for the salary comes from the convention in DatabaseConfiguration

        builder.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.City).WithMany().HasForeignKey(x => x.CityId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.JobCategory).WithMany().HasForeignKey(x => x.JobCategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.EmploymentType).WithMany().HasForeignKey(x => x.EmploymentTypeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.SeniorityLevel).WithMany().HasForeignKey(x => x.SeniorityLevelId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.WorkMode).WithMany().HasForeignKey(x => x.WorkModeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.SalaryCurrency).WithMany().HasForeignKey(x => x.SalaryCurrencyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.CreatedByUser).WithMany().HasForeignKey(x => x.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
    }
}
