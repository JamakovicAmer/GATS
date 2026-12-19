using Market.Application.Modules.Jobs.Public.Queries.Search;
using Market.Application.Common;
using System.Net;
using System.Net.Http.Json;
using static Market.Tests.JobTests.JobPostTestHelper;

namespace Market.Tests.JobTests.IntegrationTests;

/// <summary>
/// Public job search (/public/jobs). Other tests publish posts too, so every test searches by a title
/// that only it uses.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class PublicJobSearchIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public PublicJobSearchIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private static async Task<int> PublishedAsync(HttpClient owner, object request)
    {
        var id = await CreateAsync(owner, request);
        Assert.Equal(HttpStatusCode.NoContent, (await owner.PostAsync($"/JobPosts/{id}/publish", null)).StatusCode);
        return id;
    }

    private async Task<PageResult<SearchPublicJobPostsQueryDto>> SearchAsync(string query) =>
        (await _factory.CreateClient().GetFromJsonAsync<PageResult<SearchPublicJobPostsQueryDto>>($"/public/jobs?{query}"))!;

    private static string Unique(string prefix) => $"{prefix} {Guid.NewGuid():N}"[..30];

    [Fact]
    public async Task Search_ShowsOnlyPublishedPosts_NewestFirst()
    {
        var (owner, _) = await NewPublishingOwnerAsync(_factory);
        var tag = Unique("Search");
        await PublishedAsync(owner, PostRequest(title: $"{tag} older"));
        await CreateAsync(owner, PostRequest(title: $"{tag} draft"));
        await PublishedAsync(owner, PostRequest(title: $"{tag} newer"));

        var result = await SearchAsync($"search={Uri.EscapeDataString(tag)}");

        Assert.Equal([$"{tag} newer", $"{tag} older"], result.Items.Select(i => i.Title));
    }

    [Fact]
    public async Task Filters_ByCityAndCompany()
    {
        var (owner, _) = await NewPublishingOwnerAsync(_factory);
        var tag = Unique("Filters");
        await PublishedAsync(owner, PostRequest(title: $"{tag} city one", cityId: 1));
        await PublishedAsync(owner, PostRequest(title: $"{tag} city two", cityId: 2));
        var companyName = (await SearchAsync($"search={Uri.EscapeDataString(tag)}")).Items.First().CompanyName;

        var byCity = await SearchAsync($"search={Uri.EscapeDataString(tag)}&cityId=2");
        var byCompany = await SearchAsync($"search={Uri.EscapeDataString(tag)}&company={Uri.EscapeDataString(companyName[..5])}");
        var otherCompany = await SearchAsync($"search={Uri.EscapeDataString(tag)}&company=no-such-company");

        Assert.Equal([$"{tag} city two"], byCity.Items.Select(i => i.Title));
        Assert.Equal(2, byCompany.Items.Count);
        Assert.Empty(otherCompany.Items);
    }

    [Fact]
    public async Task MinSalary_ComparesAcrossCurrencies()
    {
        var (owner, _) = await NewPublishingOwnerAsync(_factory);
        var tag = Unique("Salary");
        // 2000 EUR is about 3912 KM, 1500 KM stays 1500 KM
        await PublishedAsync(owner, PostRequest(title: $"{tag} eur", salaryMin: 1500m, salaryMax: 2000m, currencyId: Eur));
        await PublishedAsync(owner, PostRequest(title: $"{tag} km", salaryMin: 1000m, salaryMax: 1500m, currencyId: Bam));
        await PublishedAsync(owner, PostRequest(title: $"{tag} none", salaryMin: null, salaryMax: null));

        var from3000 = await SearchAsync($"search={Uri.EscapeDataString(tag)}&minSalary=3000");
        var from1200 = await SearchAsync($"search={Uri.EscapeDataString(tag)}&minSalary=1200");

        Assert.Equal([$"{tag} eur"], from3000.Items.Select(i => i.Title));
        Assert.Equal(2, from1200.Items.Count);
        Assert.DoesNotContain(from1200.Items, i => i.Title.EndsWith("none"));
    }

    [Fact]
    public async Task InvalidMinSalary_Returns400()
    {
        var response = await _factory.CreateClient().GetAsync("/public/jobs?minSalary=-5");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
