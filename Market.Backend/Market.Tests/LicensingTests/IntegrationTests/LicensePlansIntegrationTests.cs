using Market.Application.Common;
using Market.Application.Modules.Licensing.LicensePlans.Queries.GetById;
using Market.Application.Modules.Licensing.LicensePlans.Queries.List;
using Market.Shared.Dtos;
using System.Net;
using System.Net.Http.Json;
using Factory = Market.Tests.CustomWebApplicationFactory<Program>;

namespace Market.Tests.LicensingTests.IntegrationTests;

/// <summary>
/// Administration of license plans (/LicensePlans, admin only). Every test creates plans with its own name,
/// so the four seeded plans stay as they are for other tests.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class LicensePlansIntegrationTests
{
    private const int Eur = 2;
    private const int Usd = 3;

    private readonly Factory _factory;

    public LicensePlansIntegrationTests(Factory factory)
    {
        _factory = factory;
    }

    private static string NewName() => $"Plan {Guid.NewGuid():N}"[..20];

    private static object PlanRequest(
        string name, decimal price = 75m, bool isFree = false, int? maxPosts = 10, int currencyId = Eur) => new
    {
        Name = name,
        Description = "Testni plan",
        Price = price,
        PriceCurrencyId = currencyId,
        DurationDays = 30,
        MaxActiveJobPosts = maxPosts,
        IsFree = isFree,
        IsActive = true,
        SortOrder = 10
    };

    private async Task<int> CreateAsync(HttpClient admin, object request)
    {
        var response = await admin.PostAsJsonAsync("/LicensePlans", request);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<Dictionary<string, int>>();
        return body!["id"];
    }

    [Fact]
    public async Task SeededPlans_AreListedInOrder()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        var page = await admin.GetFromJsonAsync<PageResult<ListLicensePlansQueryDto>>(
            "/LicensePlans?search=&paging.page=1&paging.pageSize=4");

        Assert.Equal(["Free", "Basic", "Pro", "Unlimited"], page!.Items.Select(p => p.Name));
        var unlimited = page.Items.Single(p => p.Name == "Unlimited");
        Assert.Null(unlimited.MaxActiveJobPosts);
        Assert.Equal(250m, unlimited.Price);
        Assert.Equal("EUR", unlimited.PriceCurrencyCode);
        Assert.True(page.Items.Single(p => p.Name == "Free").IsFree);
    }

    [Fact]
    public async Task List_FiltersBySearchAndFree()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        var free = await admin.GetFromJsonAsync<PageResult<ListLicensePlansQueryDto>>("/LicensePlans?isFree=true");
        var pro = await admin.GetFromJsonAsync<PageResult<ListLicensePlansQueryDto>>("/LicensePlans?search=pro");

        Assert.All(free!.Items, p => Assert.True(p.IsFree));
        Assert.Contains(pro!.Items, p => p.Name == "Pro");
        Assert.DoesNotContain(pro.Items, p => p.Name == "Basic");
    }

    [Fact]
    public async Task Create_ThenGetById_ReturnsThePlan()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var name = NewName();

        var id = await CreateAsync(admin, PlanRequest(name, price: 19.99m, maxPosts: null, currencyId: Usd));

        var plan = await admin.GetFromJsonAsync<GetLicensePlanByIdQueryDto>($"/LicensePlans/{id}");
        Assert.Equal(name, plan!.Name);
        Assert.Equal(19.99m, plan.Price);
        Assert.Equal("USD", plan.PriceCurrencyCode);
        Assert.Null(plan.MaxActiveJobPosts);
    }

    [Fact]
    public async Task Create_WithTakenName_Returns409()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        var response = await admin.PostAsJsonAsync("/LicensePlans", PlanRequest("basic"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Create_SecondFreePlan_Returns409()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        var response = await admin.PostAsJsonAsync("/LicensePlans", PlanRequest(NewName(), price: 0m, isFree: true));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Theory]
    [InlineData(10, true, "price")]     // a free plan with a price
    [InlineData(0, false, "price")]     // a paid plan without a price
    [InlineData(10.555, false, "price")] // more than 2 decimals
    public async Task Create_WithInvalidPrice_ReturnsFieldError(decimal price, bool isFree, string field)
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        var response = await admin.PostAsJsonAsync("/LicensePlans", PlanRequest(NewName(), price, isFree));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
        Assert.Contains(error!.Errors!, e => e.Field == field);
    }

    [Fact]
    public async Task Create_WithUnknownCurrency_Returns404()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        var response = await admin.PostAsJsonAsync("/LicensePlans", PlanRequest(NewName(), currencyId: 999));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_AndDelete_Plan()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var id = await CreateAsync(admin, PlanRequest(NewName()));
        var newName = NewName();

        var update = await admin.PutAsJsonAsync($"/LicensePlans/{id}", PlanRequest(newName, price: 80m, maxPosts: 12));
        Assert.Equal(HttpStatusCode.NoContent, update.StatusCode);
        var plan = await admin.GetFromJsonAsync<GetLicensePlanByIdQueryDto>($"/LicensePlans/{id}");
        Assert.Equal(newName, plan!.Name);
        Assert.Equal(12, plan.MaxActiveJobPosts);

        var delete = await admin.DeleteAsync($"/LicensePlans/{id}");
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await admin.GetAsync($"/LicensePlans/{id}")).StatusCode);
    }

    [Fact]
    public async Task NonAdmin_GetsForbidden()
    {
        var owner = await _factory.GetAuthenticatedClientAsync(Factory.NeretvaOwnerEmail, Factory.CompanyUserPassword);

        Assert.Equal(HttpStatusCode.Forbidden, (await owner.GetAsync("/LicensePlans")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden,
            (await owner.PostAsJsonAsync("/LicensePlans", PlanRequest(NewName()))).StatusCode);
    }
}
