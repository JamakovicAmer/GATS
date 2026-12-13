using Market.Domain.Entities.Jobs;

namespace Market.Infrastructure.Database.Configurations.Jobs;

public sealed class PipelineStageConfiguration : IEntityTypeConfiguration<PipelineStageEntity>
{
    public void Configure(EntityTypeBuilder<PipelineStageEntity> builder)
    {
        builder.ToTable("PipelineStages");

        builder
            .Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(PipelineStageEntity.Constraints.NameMaxLength);

        builder
            .Property(x => x.StageType)
            .HasConversion<int>();

        builder.Ignore(x => x.IsSystem);

        // the board reads the stages of one post in order
        builder.HasIndex(x => new { x.JobPostId, x.SortOrder });

        builder.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder
            .HasOne(x => x.JobPost)
            .WithMany(p => p.Stages)
            .HasForeignKey(x => x.JobPostId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
