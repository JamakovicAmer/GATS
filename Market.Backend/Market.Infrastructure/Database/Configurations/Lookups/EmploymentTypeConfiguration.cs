using Market.Domain.Entities.Lookups;

namespace Market.Infrastructure.Database.Configurations.Lookups;

public sealed class EmploymentTypeConfiguration : LookupEntityConfiguration<EmploymentTypeEntity>
{
    protected override string TableName => "EmploymentTypes";

    protected override int NameMaxLength => LookupEntity.Constraints.ShortNameMaxLength;
}
