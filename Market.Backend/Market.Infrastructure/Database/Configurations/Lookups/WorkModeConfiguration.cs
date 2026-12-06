using Market.Domain.Entities.Lookups;

namespace Market.Infrastructure.Database.Configurations.Lookups;

public sealed class WorkModeConfiguration : LookupEntityConfiguration<WorkModeEntity>
{
    protected override string TableName => "WorkModes";

    protected override int NameMaxLength => LookupEntity.Constraints.ShortNameMaxLength;
}
