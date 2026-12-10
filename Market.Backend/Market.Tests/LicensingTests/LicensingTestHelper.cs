using Market.Application.Modules.Licensing.Licenses.Commands.Purchase;
using Market.Application.Modules.Licensing.Licenses.Queries.ListOffers;
using Market.Tests.CompanyTests;
using System.Net.Http.Json;

namespace Market.Tests.LicensingTests;

/// <summary>
/// Every licensing test works with a new company, so licenses and payments of one test
/// never affect another test (the seeded companies stay without licenses).
/// </summary>
internal static class LicensingTestHelper
{
    public const int BasicPlanId = 2;
    public const int ProPlanId = 3;
    public const int FreePlanId = 1;

    /// <summary>Registers a new company and returns a client of its owner.</summary>
    public static async Task<(HttpClient Owner, int CompanyId)> NewCompanyOwnerAsync(CustomWebApplicationFactory<Program> factory)
    {
        var (company, _) = await CompanyTestHelper.RegisterCompanyAsync(factory.CreateClient());
        return (factory.WithToken(company.AccessToken), company.CompanyId);
    }

    /// <summary>Current offer price of a plan in the currency (what the owner sees before paying).</summary>
    public static async Task<decimal> OfferPriceAsync(HttpClient owner, int planId, string currency)
    {
        var offers = await owner.GetFromJsonAsync<ListLicenseOffersQueryDto>($"/Licenses/offers?currency={currency}");
        return offers!.Plans.Single(p => p.Id == planId).Price;
    }

    /// <summary>Buys a plan at the current offer price; returns the HTTP response.</summary>
    public static async Task<HttpResponseMessage> PurchaseAsync(HttpClient owner, int planId, string currency)
    {
        var price = await OfferPriceAsync(owner, planId, currency);
        return await owner.PostAsJsonAsync("/Licenses/purchase",
            new PurchaseLicenseCommand { LicensePlanId = planId, Currency = currency, ExpectedAmount = price });
    }
}
