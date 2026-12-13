using Market.Application.Common;
using Market.Application.Modules.Licensing.Licenses.Queries.ListPayments;
using Market.Domain.Entities.Licensing;
using System.Net;
using System.Net.Http.Json;
using static Market.Tests.LicensingTests.LicensingTestHelper;
using Factory = Market.Tests.CustomWebApplicationFactory<Program>;

namespace Market.Tests.LicensingTests.IntegrationTests;

/// <summary>
/// Payment and refund history of the company (GET /Licenses/payments) with paging and filters.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class PaymentHistoryIntegrationTests
{
    private readonly Factory _factory;

    public PaymentHistoryIntegrationTests(Factory factory)
    {
        _factory = factory;
    }

    /// <summary>Basic in KM, cancelled (refund in KM), then Pro in USD: three transactions.</summary>
    private async Task<HttpClient> CompanyWithHistoryAsync()
    {
        var (owner, _) = await NewCompanyOwnerAsync(_factory);
        await PurchaseAsync(owner, BasicPlanId, "BAM");
        await owner.PostAsync("/Licenses/current/cancel", null);
        await PurchaseAsync(owner, ProPlanId, "USD");
        return owner;
    }

    private static async Task<PageResult<ListPaymentTransactionsQueryDto>> ListAsync(HttpClient owner, string query = "")
    {
        return (await owner.GetFromJsonAsync<PageResult<ListPaymentTransactionsQueryDto>>($"/Licenses/payments?{query}"))!;
    }

    [Fact]
    public async Task List_ReturnsAllTransactionsNewestFirst()
    {
        var owner = await CompanyWithHistoryAsync();

        var page = await ListAsync(owner);

        Assert.Equal(3, page.TotalItems);
        Assert.Equal(
            [PaymentTransactionType.Payment, PaymentTransactionType.Refund, PaymentTransactionType.Payment],
            page.Items.Select(t => t.Type));
        Assert.Equal("Pro", page.Items[0].PlanName);
        Assert.Equal("USD", page.Items[0].Currency);
        Assert.Equal("Amer Jamakovic", page.Items[0].CreatedBy);
    }

    [Fact]
    public async Task List_FilterByType_ReturnsRefundWithItsPayment()
    {
        var owner = await CompanyWithHistoryAsync();

        var refunds = await ListAsync(owner, "type=2");

        var refund = Assert.Single(refunds.Items);
        Assert.Equal("BAM", refund.Currency);
        Assert.StartsWith("REF-", refund.Reference);
        Assert.StartsWith("SIM-", refund.RelatedReference);
    }

    [Fact]
    public async Task List_FilterByCurrencyAndSearch()
    {
        var owner = await CompanyWithHistoryAsync();

        var usd = await ListAsync(owner, "currency=usd");
        var basic = await ListAsync(owner, "search=basic");

        Assert.Equal("Pro", Assert.Single(usd.Items).PlanName);
        Assert.Equal(2, basic.TotalItems); // payment and refund of the Basic license
    }

    [Fact]
    public async Task List_FilterByDate()
    {
        var owner = await CompanyWithHistoryAsync();
        var today = DateTime.UtcNow.ToString("yyyy-MM-dd");
        var yesterday = DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-dd");

        var todayPage = await ListAsync(owner, $"fromUtc={today}&toUtc={today}");
        var beforeToday = await ListAsync(owner, $"toUtc={yesterday}");

        Assert.Equal(3, todayPage.TotalItems);
        Assert.Equal(0, beforeToday.TotalItems);
    }

    [Fact]
    public async Task List_Paging()
    {
        var owner = await CompanyWithHistoryAsync();

        var page2 = await ListAsync(owner, "paging.page=2&paging.pageSize=2");

        Assert.Equal(3, page2.TotalItems);
        Assert.Single(page2.Items);
    }

    [Fact]
    public async Task List_WithToBeforeFrom_Returns400()
    {
        var (owner, _) = await NewCompanyOwnerAsync(_factory);

        var response = await owner.GetAsync("/Licenses/payments?fromUtc=2026-12-10&toUtc=2026-12-01");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task List_ShowsOnlyTransactionsOfTheActiveCompany()
    {
        await CompanyWithHistoryAsync();
        var (otherOwner, _) = await NewCompanyOwnerAsync(_factory);

        var page = await ListAsync(otherOwner);

        Assert.Equal(0, page.TotalItems);
    }

    [Fact]
    public async Task List_ByViewer_Returns403()
    {
        var viewer = await _factory.GetAuthenticatedClientAsync(Factory.NeretvaViewerEmail, Factory.CompanyUserPassword);

        Assert.Equal(HttpStatusCode.Forbidden, (await viewer.GetAsync("/Licenses/payments")).StatusCode);
    }
}
