using Market.Domain.Entities.Lookups;

namespace Market.Infrastructure.Database.Configurations.Lookups;

public sealed class JobCategoryConfiguration : LookupEntityConfiguration<JobCategoryEntity>
{
    protected override string TableName => "JobCategories";
}
