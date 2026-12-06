using Market.Domain.Entities.Lookups;

namespace Market.Infrastructure.Database.Configurations.Lookups;

public sealed class SeniorityLevelConfiguration : LookupEntityConfiguration<SeniorityLevelEntity>
{
    protected override string TableName => "SeniorityLevels";

    protected override int NameMaxLength => LookupEntity.Constraints.ShortNameMaxLength;
}
