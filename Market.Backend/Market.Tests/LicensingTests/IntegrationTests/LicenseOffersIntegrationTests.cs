using Market.Application.Modules.Licensing.Licenses.Queries.ListOffers;
using System.Net;
using System.Net.Http.Json;
using Factory = Market.Tests.CustomWebApplicationFactory<Program>;

namespace Market.Tests.LicensingTests.IntegrationTests;

/// <summary>
/// Plan offers in the payment currency (GET /Licenses/offers, company owner only).
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class LicenseOffersIntegrationTests
{
    private readonly Factory _factory;

    public LicenseOffersIntegrationTests(Factory factory)
    {
        _factory = factory;
    }

    private Task<HttpClient> OwnerAsync() =>
        _factory.GetAuthenticatedClientAsync(Factory.NeretvaOwnerEmail, Factory.CompanyUserPassword);

    [Fact]
    public async Task Offers_InKm_ConvertEuroPricesWithFixedRate()
    {
        var owner = await OwnerAsync();

        var offers = await owner.GetFromJsonAsync<ListLicenseOffersQueryDto>("/Licenses/offers?currency=bam");

        Assert.Equal("BAM", offers!.Currency);
        var basic = offers.Plans.Single(p => p.Name == "Basic");
        Assert.Equal(50m, basic.PlanPrice);
        Assert.Equal("EUR", basic.PlanCurrency);
        // 50 × 1.95583 = 97.7915 → 97.79 (2 decimals, away from zero)
        Assert.Equal(97.79m, basic.Price);
        Assert.Equal(1.95583m, basic.Rate);
        Assert.Equal(0m, offers.Plans.Single(p => p.IsFree).Price);
    }

    [Fact]
    public async Task Offers_InPlanCurrency_KeepThePrice()
    {
        var owner = await OwnerAsync();

        var offers = await owner.GetFromJsonAsync<ListLicenseOffersQueryDto>("/Licenses/offers?currency=EUR");

        var pro = offers!.Plans.Single(p => p.Name == "Pro");
        Assert.Equal(100m, pro.Price);
        Assert.Equal(1m, pro.Rate);
    }

    [Fact]
    public async Task Offers_InUsd_UseTheSeededRate()
    {
        var owner = await OwnerAsync();

        var offers = await owner.GetFromJsonAsync<ListLicenseOffersQueryDto>("/Licenses/offers?currency=USD");

        var unlimited = offers!.Plans.Single(p => p.Name == "Unlimited");
        Assert.True(unlimited.Price > 250m, "1 EUR is worth more than 1 USD with the seeded rates");
        Assert.Equal(Math.Round(250m * unlimited.Rate, 2, MidpointRounding.AwayFromZero), unlimited.Price, 1);
    }

    [Fact]
    public async Task Offers_InCurrencyThatIsNotForPayments_Returns400()
    {
        var owner = await OwnerAsync();

        var response = await owner.GetAsync("/Licenses/offers?currency=CHF");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Offers_ForRecruiter_Returns403()
    {
        var recruiter = await _factory.GetAuthenticatedClientAsync(Factory.BosnaRecruiterEmail, Factory.CompanyUserPassword);

        var response = await recruiter.GetAsync("/Licenses/offers");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
