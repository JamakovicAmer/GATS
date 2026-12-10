using Market.Application.Modules.Licensing.Licenses.Commands.Purchase;
using Market.Application.Modules.Licensing.Licenses.Queries.GetCurrent;
using Market.Domain.Entities.Licensing;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using static Market.Tests.LicensingTests.LicensingTestHelper;
using Factory = Market.Tests.CustomWebApplicationFactory<Program>;

namespace Market.Tests.LicensingTests.IntegrationTests;

/// <summary>
/// Buying a license with a simulated payment (POST /Licenses/purchase) and the current license (GET /Licenses/current).
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class PurchaseLicenseIntegrationTests
{
    private readonly Factory _factory;

    public PurchaseLicenseIntegrationTests(Factory factory)
    {
        _factory = factory;
    }

    private async Task<PaymentTransactionEntity> LoadTransactionAsync(int id)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        return await db.PaymentTransactions
            .IgnoreQueryFilters()
            .Include(t => t.Currency)
            .Include(t => t.CompanyLicense)
            .SingleAsync(t => t.Id == id);
    }

    [Fact]
    public async Task Purchase_InEur_StoresAmountRatesAndAmountInKm()
    {
        var (owner, companyId) = await NewCompanyOwnerAsync(_factory);

        var response = await PurchaseAsync(owner, BasicPlanId, "EUR");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<PurchaseLicenseCommandDto>();
        Assert.StartsWith("SIM-", result!.Reference);

        var payment = await LoadTransactionAsync(result.TransactionId);
        Assert.Equal(companyId, payment.CompanyId);
        Assert.Equal(PaymentTransactionType.Payment, payment.Type);
        Assert.Equal("EUR", payment.Currency!.Code);
        Assert.Equal(50m, payment.Amount);
        Assert.Equal(1m, payment.ExchangeRate);
        Assert.Equal(1.95583m, payment.RateToBase);
        Assert.Equal(97.79m, payment.AmountInBase); // 50 × 1.95583 = 97.7915
        Assert.Equal("Basic", payment.CompanyLicense!.PlanName);
        Assert.Equal(5, payment.CompanyLicense.MaxActiveJobPosts);
    }

    [Fact]
    public async Task Purchase_InKm_ConvertsWithTheEuroRate()
    {
        var (owner, _) = await NewCompanyOwnerAsync(_factory);

        var response = await PurchaseAsync(owner, ProPlanId, "BAM");

        var result = await response.Content.ReadFromJsonAsync<PurchaseLicenseCommandDto>();
        var payment = await LoadTransactionAsync(result!.TransactionId);
        Assert.Equal(195.58m, payment.Amount); // 100 × 1.95583 = 195.583
        Assert.Equal(1.95583m, payment.ExchangeRate);
        Assert.Equal(1m, payment.RateToBase);
        Assert.Equal(195.58m, payment.AmountInBase);
    }

    [Fact]
    public async Task Current_AfterPurchase_ShowsTheLicense()
    {
        var (owner, _) = await NewCompanyOwnerAsync(_factory);
        var before = await owner.GetFromJsonAsync<GetCurrentLicenseQueryDto>("/Licenses/current");

        await PurchaseAsync(owner, BasicPlanId, "USD");

        var after = await owner.GetFromJsonAsync<GetCurrentLicenseQueryDto>("/Licenses/current");
        Assert.Null(before!.License);
        Assert.Equal("Basic", after!.License!.PlanName);
        Assert.Equal(30, after.License.DaysLeft);
        Assert.Equal("USD", after.License.PaidCurrency);
    }

    [Fact]
    public async Task Purchase_WhileLicenseIsValid_Returns409()
    {
        var (owner, _) = await NewCompanyOwnerAsync(_factory);
        await PurchaseAsync(owner, BasicPlanId, "EUR");

        var second = await PurchaseAsync(owner, ProPlanId, "EUR");

        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task Purchase_WithChangedPrice_Returns409AndChargesNothing()
    {
        var (owner, _) = await NewCompanyOwnerAsync(_factory);

        var response = await owner.PostAsJsonAsync("/Licenses/purchase",
            new PurchaseLicenseCommand { LicensePlanId = BasicPlanId, Currency = "EUR", ExpectedAmount = 45m });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var current = await owner.GetFromJsonAsync<GetCurrentLicenseQueryDto>("/Licenses/current");
        Assert.Null(current!.License);
    }

    [Fact]
    public async Task Purchase_OfFreePlan_Returns409()
    {
        var (owner, _) = await NewCompanyOwnerAsync(_factory);

        var response = await owner.PostAsJsonAsync("/Licenses/purchase",
            new PurchaseLicenseCommand { LicensePlanId = FreePlanId, Currency = "EUR", ExpectedAmount = 1m });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Purchase_InCurrencyThatIsNotForPayments_Returns400()
    {
        var (owner, _) = await NewCompanyOwnerAsync(_factory);

        var response = await owner.PostAsJsonAsync("/Licenses/purchase",
            new PurchaseLicenseCommand { LicensePlanId = BasicPlanId, Currency = "GBP", ExpectedAmount = 40m });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Purchase_ByRecruiter_Returns403_ButRecruiterSeesCurrentLicense()
    {
        var recruiter = await _factory.GetAuthenticatedClientAsync(Factory.BosnaRecruiterEmail, Factory.CompanyUserPassword);

        var purchase = await recruiter.PostAsJsonAsync("/Licenses/purchase",
            new PurchaseLicenseCommand { LicensePlanId = BasicPlanId, Currency = "EUR", ExpectedAmount = 50m });
        var current = await recruiter.GetAsync("/Licenses/current");

        Assert.Equal(HttpStatusCode.Forbidden, purchase.StatusCode);
        Assert.Equal(HttpStatusCode.OK, current.StatusCode);
    }

    [Fact]
    public async Task License_OfOneCompany_IsNotVisibleToAnother()
    {
        var (ownerA, _) = await NewCompanyOwnerAsync(_factory);
        var (ownerB, _) = await NewCompanyOwnerAsync(_factory);
        await PurchaseAsync(ownerA, BasicPlanId, "EUR");

        var currentB = await ownerB.GetFromJsonAsync<GetCurrentLicenseQueryDto>("/Licenses/current");

        Assert.Null(currentB!.License);
    }
}
