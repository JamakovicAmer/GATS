using Market.Domain.Entities.Applications;

namespace Market.Infrastructure.Database.Configurations.Applications;

public sealed class ApplicationStageHistoryConfiguration : IEntityTypeConfiguration<ApplicationStageHistoryEntity>
{
    public void Configure(EntityTypeBuilder<ApplicationStageHistoryEntity> builder)
    {
        builder.ToTable("ApplicationStageHistory");

        // read per application in time order
        builder.HasIndex(x => new { x.ApplicationId, x.ChangedAtUtc });

        builder.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder
            .HasOne(x => x.Application)
            .WithMany(a => a.StageHistory)
            .HasForeignKey(x => x.ApplicationId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.FromStage).WithMany().HasForeignKey(x => x.FromStageId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.ToStage).WithMany().HasForeignKey(x => x.ToStageId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.ChangedByUser).WithMany().HasForeignKey(x => x.ChangedByUserId).OnDelete(DeleteBehavior.Restrict);
    }
}
