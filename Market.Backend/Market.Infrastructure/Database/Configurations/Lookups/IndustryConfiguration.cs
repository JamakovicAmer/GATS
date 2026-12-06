using Market.Domain.Entities.Lookups;

namespace Market.Infrastructure.Database.Configurations.Lookups;

public sealed class IndustryConfiguration : LookupEntityConfiguration<IndustryEntity>
{
    protected override string TableName => "Industries";
}
