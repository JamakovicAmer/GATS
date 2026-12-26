using Market.Domain.Entities.Applications;

namespace Market.Infrastructure.Database.Configurations.Applications;

public sealed class ApplicationNoteConfiguration : IEntityTypeConfiguration<ApplicationNoteEntity>
{
    public void Configure(EntityTypeBuilder<ApplicationNoteEntity> builder)
    {
        builder.ToTable("ApplicationNotes");

        builder.Property(x => x.Text).IsRequired().HasMaxLength(ApplicationNoteEntity.Constraints.TextMaxLength);

        // notes are read per application, newest first
        builder.HasIndex(x => new { x.ApplicationId, x.CreatedAtUtc });

        builder.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Application).WithMany().HasForeignKey(x => x.ApplicationId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.AuthorUser).WithMany().HasForeignKey(x => x.AuthorUserId).OnDelete(DeleteBehavior.Restrict);
    }
}
