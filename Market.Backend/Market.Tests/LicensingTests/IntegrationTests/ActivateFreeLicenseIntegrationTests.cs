using Market.Application.Modules.Licensing.Licenses.Commands.ActivateFree;
using Market.Application.Modules.Licensing.Licenses.Queries.GetCurrent;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using static Market.Tests.LicensingTests.LicensingTestHelper;
using Factory = Market.Tests.CustomWebApplicationFactory<Program>;

namespace Market.Tests.LicensingTests.IntegrationTests;

/// <summary>
/// Free (trial) plan: no payment, once per company (POST /Licenses/activate-free).
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class ActivateFreeLicenseIntegrationTests
{
    private readonly Factory _factory;

    public ActivateFreeLicenseIntegrationTests(Factory factory)
    {
        _factory = factory;
    }

    /// <summary>Moves the company's licenses into the past, as if they had expired.</summary>
    private async Task ExpireLicensesAsync(int companyId)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        var licenses = await db.CompanyLicenses.IgnoreQueryFilters().Where(l => l.CompanyId == companyId).ToListAsync();
        foreach (var license in licenses)
        {
            license.StartsAtUtc = license.StartsAtUtc.AddDays(-60);
            license.EndsAtUtc = license.EndsAtUtc.AddDays(-60);
        }
        await db.SaveChangesAsync();
    }

    [Fact]
    public async Task ActivateFree_GivesTrialLicenseWithoutPayment()
    {
        var (owner, companyId) = await NewCompanyOwnerAsync(_factory);

        var response = await owner.PostAsync("/Licenses/activate-free", null);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<ActivateFreeLicenseCommandDto>();
        Assert.Equal("Free", result!.PlanName);

        var current = await owner.GetFromJsonAsync<GetCurrentLicenseQueryDto>("/Licenses/current");
        Assert.True(current!.FreePlanUsed);
        Assert.True(current.License!.IsFree);
        Assert.Equal(14, current.License.DaysLeft);
        Assert.Equal(1, current.License.MaxActiveJobPosts);
        Assert.Null(current.License.PaidAmount);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        Assert.False(await db.PaymentTransactions.IgnoreQueryFilters().AnyAsync(t => t.CompanyId == companyId));
    }

    [Fact]
    public async Task ActivateFree_SecondTime_EvenAfterExpiry_Returns409()
    {
        var (owner, companyId) = await NewCompanyOwnerAsync(_factory);
        await owner.PostAsync("/Licenses/activate-free", null);
        await ExpireLicensesAsync(companyId);

        var second = await owner.PostAsync("/Licenses/activate-free", null);

        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
        var current = await owner.GetFromJsonAsync<GetCurrentLicenseQueryDto>("/Licenses/current");
        Assert.Null(current!.License);
        Assert.True(current.FreePlanUsed);
    }

    [Fact]
    public async Task ActivateFree_WhilePaidLicenseIsValid_Returns409()
    {
        var (owner, _) = await NewCompanyOwnerAsync(_factory);
        await PurchaseAsync(owner, BasicPlanId, "EUR");

        var response = await owner.PostAsync("/Licenses/activate-free", null);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Purchase_AfterFreeLicenseExpired_IsAllowed()
    {
        var (owner, companyId) = await NewCompanyOwnerAsync(_factory);
        await owner.PostAsync("/Licenses/activate-free", null);
        await ExpireLicensesAsync(companyId);

        var purchase = await PurchaseAsync(owner, ProPlanId, "BAM");

        Assert.Equal(HttpStatusCode.Created, purchase.StatusCode);
    }

    [Fact]
    public async Task ActivateFree_ByViewer_Returns403()
    {
        var viewer = await _factory.GetAuthenticatedClientAsync(Factory.NeretvaViewerEmail, Factory.CompanyUserPassword);

        var response = await viewer.PostAsync("/Licenses/activate-free", null);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
