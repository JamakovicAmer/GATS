using Market.Application.Abstractions;
using Market.Infrastructure.Common;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Applications;
using Market.Domain.Entities.Jobs;
using Market.Domain.Entities.Licensing;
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

    public DbSet<LicensePlanEntity> LicensePlans => Set<LicensePlanEntity>();

    public DbSet<CompanyLicenseEntity> CompanyLicenses => Set<CompanyLicenseEntity>();

    public DbSet<PaymentTransactionEntity> PaymentTransactions => Set<PaymentTransactionEntity>();

    public DbSet<JobPostEntity> JobPosts => Set<JobPostEntity>();
    public DbSet<PipelineStageEntity> PipelineStages => Set<PipelineStageEntity>();
    public DbSet<ApplicantEntity> Applicants => Set<ApplicantEntity>();
    public DbSet<ApplicationEntity> Applications => Set<ApplicationEntity>();
    public DbSet<ApplicationNoteEntity> ApplicationNotes => Set<ApplicationNoteEntity>();
    public DbSet<ApplicationRatingEntity> ApplicationRatings => Set<ApplicationRatingEntity>();
    public DbSet<ApplicationStageHistoryEntity> ApplicationStageHistory => Set<ApplicationStageHistoryEntity>();
    public DbSet<CompanySettingsEntity> CompanySettings => Set<CompanySettingsEntity>();

    private readonly TimeProvider _clock;
    private readonly TenantContext? _tenant;

    /// <param name="tenant">
    /// Current company of the request (registered as scoped). Null only when the context is created by hand
    /// (unit tests): then no tenant data is visible, exactly as in a request without a confirmed company.
    /// </param>
    public DatabaseContext(DbContextOptions<DatabaseContext> options, TimeProvider clock, TenantContext? tenant = null)
        : base(options)
    {
        _clock = clock;
        _tenant = tenant;
    }

    /// <summary>
    /// Company whose rows the tenant query filter shows. Read by EF on every query (not cached in the model),
    /// so one model serves all companies.
    /// </summary>
    public int? CurrentCompanyId => _tenant?.CompanyId;
}
