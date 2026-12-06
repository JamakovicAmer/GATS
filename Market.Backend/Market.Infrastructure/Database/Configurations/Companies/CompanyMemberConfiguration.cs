using Market.Domain.Entities.Companies;

namespace Market.Infrastructure.Database.Configurations.Companies;

public sealed class CompanyMemberConfiguration : IEntityTypeConfiguration<CompanyMemberEntity>
{
    public void Configure(EntityTypeBuilder<CompanyMemberEntity> builder)
    {
        builder
            .ToTable("CompanyMembers");

        builder
            .Property(x => x.EmployeeCode)
            .IsRequired()
            .HasMaxLength(CompanyMemberEntity.Constraints.EmployeeCodeMaxLength);

        builder
            .Property(x => x.Role)
            .HasConversion<int>();

        // Employee codes are unique inside one company, not globally.
        builder
            .HasIndex(x => new { x.CompanyId, x.EmployeeCode })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        // A user is a member of the same company at most once.
        builder
            .HasIndex(x => new { x.CompanyId, x.UserId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder
            .HasOne(x => x.Company)
            .WithMany(x => x.Members)
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
