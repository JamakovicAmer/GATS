using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Applications;
using Market.Domain.Entities.Jobs;
using Market.Domain.Entities.Licensing;
using Market.Domain.Entities.Lookups;

namespace Market.Application.Abstractions;

// Application layer
public interface IAppDbContext
{
    DbSet<MarketUserEntity> Users { get; }
    DbSet<RefreshTokenEntity> RefreshTokens { get; }
    DbSet<PasswordResetTokenEntity> PasswordResetTokens { get; }

    DbSet<CurrencyEntity> Currencies { get; }
    DbSet<ExchangeRateEntity> ExchangeRates { get; }

    DbSet<CityEntity> Cities { get; }
    DbSet<IndustryEntity> Industries { get; }
    DbSet<JobCategoryEntity> JobCategories { get; }
    DbSet<EmploymentTypeEntity> EmploymentTypes { get; }
    DbSet<SeniorityLevelEntity> SeniorityLevels { get; }
    DbSet<WorkModeEntity> WorkModes { get; }

    DbSet<CompanyEntity> Companies { get; }
    DbSet<CompanyMemberEntity> CompanyMembers { get; }

    DbSet<LicensePlanEntity> LicensePlans { get; }

    DbSet<CompanyLicenseEntity> CompanyLicenses { get; }

    DbSet<PaymentTransactionEntity> PaymentTransactions { get; }

    DbSet<JobPostEntity> JobPosts { get; }
    DbSet<PipelineStageEntity> PipelineStages { get; }
    DbSet<ApplicantEntity> Applicants { get; }
    DbSet<ApplicationEntity> Applications { get; }
    DbSet<ApplicationNoteEntity> ApplicationNotes { get; }
    DbSet<ApplicationRatingEntity> ApplicationRatings { get; }
    DbSet<ApplicationStageHistoryEntity> ApplicationStageHistory { get; }
    DbSet<CompanySettingsEntity> CompanySettings { get; }

    Task<int> SaveChangesAsync(CancellationToken ct);
}
