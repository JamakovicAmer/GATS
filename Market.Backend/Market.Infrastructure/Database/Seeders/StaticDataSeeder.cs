using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Licensing;
using Market.Domain.Entities.Lookups;

namespace Market.Infrastructure.Database.Seeders;

/// <summary>
/// Static (reference) data that every environment needs, including production.
/// It is written into the migration with <c>HasData</c>, so it needs fixed Ids and fixed dates
/// (a value such as <c>DateTime.UtcNow</c> would change the model and create a new migration every time).
/// Demo data for development belongs in <see cref="DynamicDataSeeder"/>.
/// </summary>
public static class StaticDataSeeder
{
    private static readonly DateTime SeedDateUtc = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static void Seed(ModelBuilder modelBuilder)
    {
        SeedCurrencies(modelBuilder);
        SeedLookups(modelBuilder);
        SeedLicensePlans(modelBuilder);
    }

    /// <summary>
    /// License plans from the approved topic, priced in EUR (currency Id 2). Production data: companies can buy
    /// them right after deployment; the administrator can change or add plans later.
    /// </summary>
    private static void SeedLicensePlans(ModelBuilder modelBuilder)
    {
        const int eur = 2;

        modelBuilder.Entity<LicensePlanEntity>().HasData(
            new LicensePlanEntity
            {
                Id = 1, Name = "Free", Description = "Probni period: jedan oglas, jednom po firmi.",
                Price = 0m, PriceCurrencyId = eur, DurationDays = 14, MaxActiveJobPosts = 1,
                IsFree = true, IsActive = true, SortOrder = 1, CreatedAtUtc = SeedDateUtc
            },
            new LicensePlanEntity
            {
                Id = 2, Name = "Basic", Description = "Za male firme: do 5 aktivnih oglasa.",
                Price = 50m, PriceCurrencyId = eur, DurationDays = 30, MaxActiveJobPosts = 5,
                IsFree = false, IsActive = true, SortOrder = 2, CreatedAtUtc = SeedDateUtc
            },
            new LicensePlanEntity
            {
                Id = 3, Name = "Pro", Description = "Za firme koje stalno zapošljavaju: do 20 aktivnih oglasa.",
                Price = 100m, PriceCurrencyId = eur, DurationDays = 30, MaxActiveJobPosts = 20,
                IsFree = false, IsActive = true, SortOrder = 3, CreatedAtUtc = SeedDateUtc
            },
            new LicensePlanEntity
            {
                Id = 4, Name = "Unlimited", Description = "Bez ograničenja broja aktivnih oglasa.",
                Price = 250m, PriceCurrencyId = eur, DurationDays = 30, MaxActiveJobPosts = null,
                IsFree = false, IsActive = true, SortOrder = 4, CreatedAtUtc = SeedDateUtc
            });
    }

    /// <summary>
    /// Currencies and the fixed EUR rate. Rates of the other currencies change every day,
    /// so they are not reference data: in development they come from <see cref="DynamicDataSeeder"/>,
    /// otherwise the administrator enters them (or enables the exchange rate provider).
    /// </summary>
    private static void SeedCurrencies(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CurrencyEntity>().HasData(
            new CurrencyEntity { Id = 1, Code = "BAM", Name = "Konvertibilna marka", Symbol = "KM", DecimalPlaces = 2, IsBase = true, IsEnabled = true, CreatedAtUtc = SeedDateUtc },
            new CurrencyEntity { Id = 2, Code = "EUR", Name = "Euro", Symbol = "€", DecimalPlaces = 2, IsBase = false, IsEnabled = true, CreatedAtUtc = SeedDateUtc },
            new CurrencyEntity { Id = 3, Code = "USD", Name = "Američki dolar", Symbol = "$", DecimalPlaces = 2, IsBase = false, IsEnabled = true, CreatedAtUtc = SeedDateUtc },
            new CurrencyEntity { Id = 4, Code = "CHF", Name = "Švicarski franak", Symbol = "CHF", DecimalPlaces = 2, IsBase = false, IsEnabled = true, CreatedAtUtc = SeedDateUtc },
            new CurrencyEntity { Id = 5, Code = "GBP", Name = "Britanska funta", Symbol = "£", DecimalPlaces = 2, IsBase = false, IsEnabled = true, CreatedAtUtc = SeedDateUtc },
            new CurrencyEntity { Id = 6, Code = "RSD", Name = "Srpski dinar", Symbol = "RSD", DecimalPlaces = 2, IsBase = false, IsEnabled = true, CreatedAtUtc = SeedDateUtc });

        // The KM has been pegged to the euro since 1999 (currency board): 1 EUR = 1.95583 KM.
        modelBuilder.Entity<ExchangeRateEntity>().HasData(
            new ExchangeRateEntity
            {
                Id = 1,
                CurrencyId = 2,
                RateToBase = ExchangeRateEntity.EurRateToBam,
                ValidFromUtc = new DateTime(1999, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                Source = "CBBiH (fiksni kurs)",
                CreatedAtUtc = SeedDateUtc
            });
    }

    /// <summary>
    /// Values offered in dropdowns. Ids are fixed because job posts and companies will reference them.
    /// </summary>
    private static void SeedLookups(ModelBuilder modelBuilder)
    {
        (string Name, string CountryCode)[] cityValues =
        [
            ("Banja Luka", "BA"), ("Bihać", "BA"), ("Bijeljina", "BA"), ("Brčko", "BA"), ("Cazin", "BA"),
            ("Doboj", "BA"), ("Goražde", "BA"), ("Konjic", "BA"), ("Livno", "BA"), ("Mostar", "BA"),
            ("Prijedor", "BA"), ("Sarajevo", "BA"), ("Široki Brijeg", "BA"), ("Travnik", "BA"), ("Trebinje", "BA"),
            ("Tuzla", "BA"), ("Visoko", "BA"), ("Zenica", "BA"),
            ("Zagreb", "HR"), ("Split", "HR"), ("Beograd", "RS"), ("Novi Sad", "RS"), ("Podgorica", "ME")
        ];
        var cities = cityValues
            .Select((c, i) => new CityEntity { Id = i + 1, Name = c.Name, CountryCode = c.CountryCode, CreatedAtUtc = SeedDateUtc })
            .ToArray();
        modelBuilder.Entity<CityEntity>().HasData(cities);

        modelBuilder.Entity<IndustryEntity>().HasData(Lookup<IndustryEntity>(
            "Information technology", "Finance and banking", "Retail", "Manufacturing", "Healthcare", "Education",
            "Construction", "Telecommunications", "Hospitality and tourism", "Logistics and transport",
            "Marketing and media", "Public sector"));

        modelBuilder.Entity<JobCategoryEntity>().HasData(Lookup<JobCategoryEntity>(
            "Software development", "Design", "Sales", "Marketing", "Customer support", "Finance and accounting",
            "Human resources", "Administration", "Engineering", "Healthcare", "Logistics", "Management"));

        modelBuilder.Entity<EmploymentTypeEntity>().HasData(Lookup<EmploymentTypeEntity>(
            "Full-time", "Part-time", "Contract", "Temporary", "Internship"));

        // SortOrder follows the Id here: from the least to the most senior level.
        var seniorityLevels = Lookup<SeniorityLevelEntity>("Intern", "Junior", "Mid-level", "Senior", "Lead");
        foreach (var level in seniorityLevels)
        {
            level.SortOrder = level.Id;
        }
        modelBuilder.Entity<SeniorityLevelEntity>().HasData(seniorityLevels);

        modelBuilder.Entity<WorkModeEntity>().HasData(Lookup<WorkModeEntity>(
            "On-site", "Hybrid", "Remote"));
    }

    /// <summary>
    /// Creates seed rows with Ids 1, 2, 3... in the given order.
    /// </summary>
    private static TEntity[] Lookup<TEntity>(params string[] names)
        where TEntity : LookupEntity, new()
    {
        return names
            .Select((name, i) => new TEntity { Id = i + 1, Name = name, CreatedAtUtc = SeedDateUtc })
            .ToArray();
    }
}
