using Market.Application.Common;
using Market.Domain.Entities.Companies;
using Market.Infrastructure.Common;
using Microsoft.Extensions.Time.Testing;

namespace Market.Tests.CompanyTests.UnitTests;

/// <summary>
/// Company A must never read or change data of company B: the global tenant query filter
/// and <see cref="TenantSaveChangesInterceptor"/>, tested directly on the database context.
/// CompanyMembers is used as the tenant entity (it has a CompanyId).
/// </summary>
public class TenantIsolationUnitTests
{
    private const int CompanyA = 1;
    private const int CompanyB = 2;

    private readonly string _databaseName = Guid.NewGuid().ToString();
    private readonly FakeTimeProvider _time = new();

    /// <summary>
    /// A context like in a request: <paramref name="companyId"/> = confirmed company, null = none confirmed yet.
    /// </summary>
    private DatabaseContext CreateContext(int? companyId)
    {
        var tenant = new TenantContext();
        if (companyId is not null)
            tenant.Set(companyId.Value);

        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(_databaseName)
            .AddInterceptors(new TenantSaveChangesInterceptor(tenant))
            .Options;

        return new DatabaseContext(options, _time, tenant);
    }

    private static CompanyMemberEntity Member(int companyId, int userId, string code, bool isDeleted = false) => new()
    {
        CompanyId = companyId,
        UserId = userId,
        EmployeeCode = code,
        Role = CompanyRole.Recruiter,
        IsActive = true,
        IsDeleted = isDeleted
    };

    /// <summary>Two members in company A (one of them deleted) and two in company B.</summary>
    private async Task SeedAsync()
    {
        // without a company (like seeding): rows name their company themselves
        await using var db = CreateContext(null);
        db.CompanyMembers.AddRange(
            Member(CompanyA, 1, "0001"),
            Member(CompanyA, 2, "0002"),
            Member(CompanyB, 3, "0001"),
            Member(CompanyB, 4, "0002"));
        await db.SaveChangesAsync();

        var deleted = await db.CompanyMembers.IgnoreQueryFilters().SingleAsync(m => m.UserId == 2);
        db.CompanyMembers.Remove(deleted); // soft delete
        await db.SaveChangesAsync();
    }

    [Fact]
    public async Task Query_ReturnsOnlyRowsOfTheCurrentCompany()
    {
        await SeedAsync();
        await using var db = CreateContext(CompanyA);

        var members = await db.CompanyMembers.ToListAsync();

        var member = Assert.Single(members); // the deleted one is hidden too
        Assert.Equal(1, member.UserId);
    }

    [Fact]
    public async Task Query_ByIdOfAnotherCompany_FindsNothing()
    {
        await SeedAsync();
        int idInCompanyB;
        await using (var setup = CreateContext(CompanyB))
            idInCompanyB = (await setup.CompanyMembers.FirstAsync()).Id;

        await using var db = CreateContext(CompanyA);

        Assert.Null(await db.CompanyMembers.FirstOrDefaultAsync(m => m.Id == idInCompanyB));
    }

    [Fact]
    public async Task Query_WithoutConfirmedCompany_ReturnsNothing()
    {
        await SeedAsync();
        await using var db = CreateContext(null);

        Assert.Empty(await db.CompanyMembers.ToListAsync());
    }

    [Fact]
    public async Task IgnoringOnlyTheTenantFilter_ShowsAllCompanies_ButStillHidesDeletedRows()
    {
        await SeedAsync();
        await using var db = CreateContext(CompanyA);

        var members = await db.CompanyMembers.IgnoreQueryFilters([QueryFilters.Tenant]).ToListAsync();

        Assert.Equal(3, members.Count);
        Assert.DoesNotContain(members, m => m.UserId == 2);
    }

    [Fact]
    public async Task Insert_WithoutCompany_GetsTheCurrentCompany()
    {
        await using var db = CreateContext(CompanyA);
        var member = Member(0, 5, "0003");

        db.CompanyMembers.Add(member);
        await db.SaveChangesAsync();

        Assert.Equal(CompanyA, member.CompanyId);
    }

    [Fact]
    public async Task Insert_ForAnotherCompany_IsRefused()
    {
        await using var db = CreateContext(CompanyA);
        db.CompanyMembers.Add(Member(CompanyB, 5, "0003"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task Update_RowOfAnotherCompany_IsRefused()
    {
        await SeedAsync();
        await using var db = CreateContext(CompanyA);

        // even if a query switches the filter off by mistake, the row cannot be saved
        var foreign = await db.CompanyMembers.IgnoreQueryFilters([QueryFilters.Tenant]).FirstAsync(m => m.CompanyId == CompanyB);
        foreign.IsActive = false;

        await Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task MovingRowToAnotherCompany_IsRefused()
    {
        await SeedAsync();
        await using var db = CreateContext(CompanyA);
        var own = await db.CompanyMembers.FirstAsync();

        own.CompanyId = CompanyB;

        await Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync());
    }
}
