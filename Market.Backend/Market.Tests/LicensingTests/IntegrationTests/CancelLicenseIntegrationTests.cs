using Market.Application.Modules.Licensing.Licenses.Commands.Cancel;
using Market.Application.Modules.Licensing.Licenses.Commands.Purchase;
using Market.Application.Modules.Licensing.Licenses.Queries.GetCurrent;
using Market.Application.Modules.Licensing.Licenses.Queries.RefundPreview;
using Market.Domain.Entities.Licensing;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using static Market.Tests.LicensingTests.LicensingTestHelper;
using Factory = Market.Tests.CustomWebApplicationFactory<Program>;

namespace Market.Tests.LicensingTests.IntegrationTests;

/// <summary>
/// Cancelling the current license with a pro-rata refund in the original currency
/// (GET /Licenses/current/refund-preview, POST /Licenses/current/cancel).
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class CancelLicenseIntegrationTests
{
    private readonly Factory _factory;

    public CancelLicenseIntegrationTests(Factory factory)
    {
        _factory = factory;
    }

    /// <summary>Moves the license 10 days into the past, as if 10 days had been used.</summary>
    private async Task UseDaysAsync(int companyId, int days)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        var license = await db.CompanyLicenses.IgnoreQueryFilters().SingleAsync(l => l.CompanyId == companyId);
        license.StartsAtUtc = license.StartsAtUtc.AddDays(-days);
        license.EndsAtUtc = license.EndsAtUtc.AddDays(-days);
        await db.SaveChangesAsync();
    }

    [Fact]
    public async Task Cancel_AfterTenDays_RefundsUnusedDaysInOriginalCurrencyAndRate()
    {
        var (owner, companyId) = await NewCompanyOwnerAsync(_factory);
        var purchase = await (await PurchaseAsync(owner, BasicPlanId, "BAM")).Content.ReadFromJsonAsync<PurchaseLicenseCommandDto>();
        await UseDaysAsync(companyId, 10);

        var preview = await owner.GetFromJsonAsync<GetRefundPreviewQueryDto>("/Licenses/current/refund-preview");
        var response = await owner.PostAsync("/Licenses/current/cancel", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<CancelLicenseCommandDto>();
        // paid 97.79 KM; 19 whole days of 30 left: 97.79 × 19 / 30 = 61.933… → 61.93
        Assert.Equal(19, result!.UnusedDays);
        Assert.Equal(61.93m, result.RefundAmount);
        Assert.Equal("BAM", result.Currency);
        Assert.StartsWith("REF-", result.RefundReference);
        Assert.Equal(preview!.RefundAmount, result.RefundAmount);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        var refund = await db.PaymentTransactions.IgnoreQueryFilters()
            .SingleAsync(t => t.CompanyId == companyId && t.Type == PaymentTransactionType.Refund);
        var payment = await db.PaymentTransactions.IgnoreQueryFilters().SingleAsync(t => t.Id == purchase!.TransactionId);
        Assert.Equal(payment.Id, refund.RelatedTransactionId);
        Assert.Equal(payment.CurrencyId, refund.CurrencyId);
        Assert.Equal(payment.ExchangeRate, refund.ExchangeRate);
        Assert.Equal(61.93m, refund.AmountInBase);
    }

    [Fact]
    public async Task Cancel_InEur_RefundsInEur()
    {
        var (owner, _) = await NewCompanyOwnerAsync(_factory);
        await PurchaseAsync(owner, ProPlanId, "EUR");

        var result = await (await owner.PostAsync("/Licenses/current/cancel", null))
            .Content.ReadFromJsonAsync<CancelLicenseCommandDto>();

        // 100 EUR, 29 of 30 days: 96.666… → 96.66
        Assert.Equal(96.66m, result!.RefundAmount);
        Assert.Equal("EUR", result.Currency);
    }

    [Fact]
    public async Task Cancel_ThenNewPlanCanBeBought()
    {
        var (owner, _) = await NewCompanyOwnerAsync(_factory);
        await PurchaseAsync(owner, BasicPlanId, "EUR");

        await owner.PostAsync("/Licenses/current/cancel", null);
        var current = await owner.GetFromJsonAsync<GetCurrentLicenseQueryDto>("/Licenses/current");
        var second = await PurchaseAsync(owner, ProPlanId, "USD");

        Assert.Null(current!.License);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
    }

    [Fact]
    public async Task Cancel_FreeLicense_HasNoRefund_AndFreePlanStaysUsed()
    {
        var (owner, companyId) = await NewCompanyOwnerAsync(_factory);
        await owner.PostAsync("/Licenses/activate-free", null);

        var result = await (await owner.PostAsync("/Licenses/current/cancel", null))
            .Content.ReadFromJsonAsync<CancelLicenseCommandDto>();
        var again = await owner.PostAsync("/Licenses/activate-free", null);

        Assert.Equal(0m, result!.RefundAmount);
        Assert.Null(result.RefundReference);
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        Assert.False(await db.PaymentTransactions.IgnoreQueryFilters().AnyAsync(t => t.CompanyId == companyId));
    }

    [Fact]
    public async Task Cancel_WithoutLicense_Returns404()
    {
        var (owner, _) = await NewCompanyOwnerAsync(_factory);

        Assert.Equal(HttpStatusCode.NotFound, (await owner.PostAsync("/Licenses/current/cancel", null)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await owner.GetAsync("/Licenses/current/refund-preview")).StatusCode);
    }

    [Fact]
    public async Task Cancel_ByRecruiter_Returns403()
    {
        var recruiter = await _factory.GetAuthenticatedClientAsync(Factory.NeretvaRecruiterEmail, Factory.CompanyUserPassword);

        var response = await recruiter.PostAsync("/Licenses/current/cancel", null);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
