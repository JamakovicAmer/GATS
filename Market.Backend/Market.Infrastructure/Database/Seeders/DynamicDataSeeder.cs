using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Market.Domain.Entities.Companies;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Identity;

namespace Market.Infrastructure.Database.Seeders;

/// <summary>
/// Runtime seeder, called at application startup (Development and Testing only).
/// Inserts demo/test data that is not part of the migrations.
/// </summary>
public static class DynamicDataSeeder
{
    public static async Task SeedAsync(DatabaseContext context)
    {
        // The schema is not created here: DatabaseInitializer runs the migrations (SQL Server)
        // or EnsureCreated (in-memory database in tests) before seeding.

        await SeedUsersAsync(context);
        await SeedCompaniesAsync(context);
        await SeedExchangeRatesAsync(context);
    }

    /// <summary>Password of every demo company user.</summary>
    public const string CompanyUserPassword = "Company123!";

    /// <summary>
    /// Two demo companies with a user for every company role:
    /// <list type="bullet">
    /// <item>Neretva Soft (Mostar): Owner, Recruiter, Viewer,</item>
    /// <item>Bosna Logistika (Sarajevo): Owner, Recruiter, and the Neretva Soft recruiter as Viewer –
    /// a user in two companies, to show the company switcher.</item>
    /// </list>
    /// Each company is added only if its slug does not exist yet; existing users (by email) are reused.
    /// The context has no current company here, so every membership names its company itself.
    /// </summary>
    private static async Task SeedCompaniesAsync(DatabaseContext context)
    {
        var hasher = new PasswordHasher<MarketUserEntity>();
        var it = await context.Industries.FirstAsync(i => i.Name == "Information technology");
        var logistics = await context.Industries.FirstAsync(i => i.Name == "Logistics and transport");
        var mostar = await context.Cities.FirstAsync(c => c.Name == "Mostar");
        var sarajevo = await context.Cities.FirstAsync(c => c.Name == "Sarajevo");

        async Task<MarketUserEntity> UserAsync(string firstname, string lastname, string email, string phone)
        {
            var existing = await context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (existing is not null)
                return existing;

            var user = new MarketUserEntity
            {
                Firstname = firstname,
                Lastname = lastname,
                Email = email,
                Phone = phone,
                PasswordHash = hasher.HashPassword(null!, CompanyUserPassword),
                IsAdmin = false,
                IsEnabled = true
            };
            context.Users.Add(user);
            return user;
        }

        var neretvaOwner = await UserAsync("Amer", "Buza", "vlasnik@neretvasoft.local", "+387 61 111 001");
        var neretvaRecruiter = await UserAsync("Amar", "Sehic", "regruter@neretvasoft.local", "+387 61 111 002");
        var neretvaViewer = await UserAsync("Armin", "Ihtijarevic", "posmatrac@neretvasoft.local", "+387 61 111 003");
        var bosnaOwner = await UserAsync("Amar", "Jamakovic", "vlasnik@bosnalogistika.local", "+387 62 222 001");
        var bosnaRecruiter = await UserAsync("Armin", "Buza", "regruter@bosnalogistika.local", "+387 62 222 002");

        await AddCompanyAsync(context, new CompanyEntity
        {
            Name = "Neretva Soft d.o.o.",
            Slug = "neretva-soft-d-o-o",
            Description = "Razvijamo web i mobilne aplikacije za klijente iz regije i EU.",
            Mission = "Kvalitetan softver isporučen na vrijeme.",
            Vision = "Najpoželjniji IT poslodavac u Hercegovini.",
            IndustryId = it.Id,
            EmployeeCount = 45,
            FoundedYear = 2014,
            Website = "https://neretvasoft.local",
            Email = "info@neretvasoft.local",
            Phone = "+387 36 100 200",
            Address = "Kneza Domagoja 12",
            CityId = mostar.Id,
            IsActive = true
        },
        [(neretvaOwner, CompanyRole.Owner), (neretvaRecruiter, CompanyRole.Recruiter), (neretvaViewer, CompanyRole.Viewer)]);

        await AddCompanyAsync(context, new CompanyEntity
        {
            Name = "Bosna Logistika d.o.o.",
            Slug = "bosna-logistika-d-o-o",
            Description = "Međunarodni drumski transport i skladištenje.",
            Mission = "Sigurna i tačna isporuka robe.",
            Vision = "Vodeća logistička firma u BiH.",
            IndustryId = logistics.Id,
            EmployeeCount = 120,
            FoundedYear = 2005,
            Website = "https://bosnalogistika.local",
            Email = "kontakt@bosnalogistika.local",
            Phone = "+387 33 300 400",
            Address = "Džemala Bijedića 160",
            CityId = sarajevo.Id,
            IsActive = true
        },
        [(bosnaOwner, CompanyRole.Owner), (bosnaRecruiter, CompanyRole.Recruiter), (neretvaRecruiter, CompanyRole.Viewer)]);
    }

    /// <summary>
    /// Adds the company with its members (employee codes 0001, 0002... in the given order), unless the slug exists.
    /// </summary>
    private static async Task AddCompanyAsync(
        DatabaseContext context,
        CompanyEntity company,
        (MarketUserEntity User, CompanyRole Role)[] members)
    {
        // deleted companies count too: a slug is never reused
        if (await context.Companies.IgnoreQueryFilters().AnyAsync(c => c.Slug == company.Slug))
            return;

        var joinedAtUtc = DateTime.UtcNow.AddDays(-60);
        for (var i = 0; i < members.Length; i++)
        {
            company.Members.Add(new CompanyMemberEntity
            {
                User = members[i].User,
                Role = members[i].Role,
                EmployeeCode = (i + 1).ToString("0000"),
                // a few minutes apart: the first company a user joined is the default active one
                JoinedAtUtc = joinedAtUtc.AddMinutes(i),
                IsActive = true
            });
        }

        context.Companies.Add(company);
        await context.SaveChangesAsync();
        Console.WriteLine($"✅ Dynamic seed: company \"{company.Name}\" with {members.Length} members added.");
    }

    /// <summary>
    /// Creates demo users if there are none yet.
    /// IsAdmin and IsEnabled are set explicitly (IsEnabled has no default value in the database).
    /// Company owners, recruiters and viewers are added with the companies (see SeedCompaniesAsync).
    /// </summary>
    private static async Task SeedUsersAsync(DatabaseContext context)
    {
        if (await context.Users.AnyAsync())
            return;

        var hasher = new PasswordHasher<MarketUserEntity>();

        var admin = new MarketUserEntity
        {
            Firstname = "Admin",
            Lastname = "Market",
            Email = "admin@market.local",
            PasswordHash = hasher.HashPassword(null!, "Admin123!"),
            Address = "Maršala Tita 1",
            City = "Sarajevo",
            Phone = "+387 33 123 456",
            IsAdmin = true,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var dummyForSwagger = new MarketUserEntity
        {
            Firstname = "Swagger",
            Lastname = "Demo",
            Email = "string",
            PasswordHash = hasher.HashPassword(null!, "string"),
            Address = "Zmaja od Bosne 8",
            City = "Sarajevo",
            IsAdmin = false,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var dummyForTests = new MarketUserEntity
        {
            Firstname = "Test",
            Lastname = "User",
            Email = "test",
            PasswordHash = hasher.HashPassword(null!, "test123"),
            Address = "Titova 3",
            City = "Tuzla",
            IsAdmin = false,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        // Demo users without a platform role
        var customer1 = new MarketUserEntity
        {
            Firstname = "Nina",
            Lastname = "Bijedić",
            Email = "nina.bijedic@email.com",
            PasswordHash = hasher.HashPassword(null!, "Customer123!"),
            Address = "Bulevar Meše Selimovića 15",
            City = "Sarajevo",
            Phone = "+387 61 234 567",
            IsAdmin = false,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow.AddDays(-30)
        };

        var customer2 = new MarketUserEntity
        {
            Firstname = "Iris",
            Lastname = "Memić",
            Email = "iris.memic@email.com",
            PasswordHash = hasher.HashPassword(null!, "Customer123!"),
            Address = "Kneza Domagoja 22",
            City = "Mostar",
            IsAdmin = false,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow.AddDays(-25)
        };

        var customer3 = new MarketUserEntity
        {
            Firstname = "Azra",
            Lastname = "Smajić",
            Email = "azra.smajic@email.com",
            PasswordHash = hasher.HashPassword(null!, "Customer123!"),
            Address = "Trg slobode 4",
            City = "Tuzla",
            IsAdmin = false,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow.AddDays(-20)
        };

        context.Users.AddRange(
            admin,
            dummyForSwagger,
            dummyForTests,
            customer1,
            customer2,
            customer3
        );

        await context.SaveChangesAsync();
        Console.WriteLine("✅ Dynamic seed: demo users added.");
    }

    /// <summary>
    /// Approximate USD, CHF, GBP and RSD rates on four dates in 2026, so conversion works right after startup.
    /// Currencies and the fixed EUR rate (1.95583) come from the migration (StaticDataSeeder).
    /// These are not real rates: in production an administrator enters them or they are downloaded via ExchangeRates:Provider.
    /// </summary>
    private static async Task SeedExchangeRatesAsync(DatabaseContext context)
    {
        const string source = "Seed (približno)";

        if (await context.ExchangeRates.AnyAsync(r => r.Source == source))
            return;

        // KM za 1 jedinicu valute, redom za 01.01, 01.04, 01.07. i 01.10.2026.
        var approximateRates = new Dictionary<string, decimal[]>
        {
            ["USD"] = [1.6650m, 1.6800m, 1.6600m, 1.6750m],
            ["CHF"] = [2.0900m, 2.1000m, 2.0850m, 2.0950m],
            ["GBP"] = [2.2400m, 2.2550m, 2.2300m, 2.2450m],
            ["RSD"] = [0.016690m, 0.016685m, 0.016692m, 0.016688m]
        };

        DateTime[] validFromDates =
        [
            new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 7, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 10, 1, 0, 0, 0, DateTimeKind.Utc)
        ];

        var codes = approximateRates.Keys.ToList();
        var currencyIdsByCode = await context.Currencies
            .Where(c => codes.Contains(c.Code))
            .ToDictionaryAsync(c => c.Code, c => c.Id);

        var rates = new List<ExchangeRateEntity>();
        foreach (var (code, values) in approximateRates)
        {
            if (!currencyIdsByCode.TryGetValue(code, out var currencyId))
                continue;

            for (var i = 0; i < validFromDates.Length; i++)
            {
                rates.Add(new ExchangeRateEntity
                {
                    CurrencyId = currencyId,
                    RateToBase = values[i],
                    ValidFromUtc = validFromDates[i],
                    Source = source,
                    CreatedAtUtc = DateTime.UtcNow
                });
            }
        }

        context.ExchangeRates.AddRange(rates);
        await context.SaveChangesAsync();

        Console.WriteLine($"✅ Dynamic seed: {rates.Count} approximate exchange rates added.");
    }
}
