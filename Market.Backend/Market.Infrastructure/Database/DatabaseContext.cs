using Market.Application.Abstractions;
using Market.Domain.Entities.Companies;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Lookups;

namespace Market.Infrastructure.Database;

public partial class DatabaseContext : DbContext, IAppDbContext
{
    public DbSet<MarketUserEntity> Users => Set<MarketUserEntity>();
    public DbSet<RefreshTokenEntity> RefreshTokens => Set<RefreshTokenEntity>();
    public DbSet<PasswordResetTokenEntity> PasswordResetTokens => Set<PasswordResetTokenEntity>();

    public DbSet<CurrencyEntity> Currencies => Set<CurrencyEntity>();
    public DbSet<ExchangeRateEntity> ExchangeRates => Set<ExchangeRateEntity>();

    public DbSet<CityEntity> Cities => Set<CityEntity>();
    public DbSet<IndustryEntity> Industries => Set<IndustryEntity>();
    public DbSet<JobCategoryEntity> JobCategories => Set<JobCategoryEntity>();
    public DbSet<EmploymentTypeEntity> EmploymentTypes => Set<EmploymentTypeEntity>();
    public DbSet<SeniorityLevelEntity> SeniorityLevels => Set<SeniorityLevelEntity>();
    public DbSet<WorkModeEntity> WorkModes => Set<WorkModeEntity>();

    public DbSet<CompanyEntity> Companies => Set<CompanyEntity>();
    public DbSet<CompanyMemberEntity> CompanyMembers => Set<CompanyMemberEntity>();

    private readonly TimeProvider _clock;
    public DatabaseContext(DbContextOptions<DatabaseContext> options, TimeProvider clock) : base(options)
    {
        _clock = clock;
    }
}
