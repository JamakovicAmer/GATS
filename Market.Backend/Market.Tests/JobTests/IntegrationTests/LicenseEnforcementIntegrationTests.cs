using Market.Application.Common;
using Market.Application.Modules.Jobs.JobPosts.Queries.PublishingStatus;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using static Market.Tests.JobTests.JobPostTestHelper;
using static Market.Tests.LicensingTests.LicensingTestHelper;

namespace Market.Tests.JobTests.IntegrationTests;

/// <summary>
/// Flow 2: publishing needs a valid license, and the plan limits how many posts are published at the same time.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class LicenseEnforcementIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public LicenseEnforcementIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private static Task<HttpResponseMessage> PublishAsync(HttpClient client, int postId) =>
        client.PostAsync($"/JobPosts/{postId}/publish", null);

    private static async Task<GetPublishingStatusQueryDto> StatusAsync(HttpClient client) =>
        (await client.GetFromJsonAsync<GetPublishingStatusQueryDto>("/JobPosts/publishing-status"))!;

    [Fact]
    public async Task WithoutLicense_PublishIsRefused()
    {
        var (owner, _) = await NewCompanyOwnerAsync(_factory);
        var postId = await CreateAsync(owner, PostRequest());

        var response = await PublishAsync(owner, postId);
        var status = await StatusAsync(owner);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.False(status.HasValidLicense);
        Assert.False(status.CanPublish);
        Assert.Equal(0, status.PublishedCount);
    }

    [Fact]
    public async Task FreePlan_AllowsOnePublishedPost_AndClosingFreesThePlace()
    {
        var (owner, _) = await NewCompanyOwnerAsync(_factory);
        Assert.Equal(HttpStatusCode.Created, (await owner.PostAsync("/Licenses/activate-free", null)).StatusCode);
        var first = await CreateAsync(owner, PostRequest(title: "First"));
        var second = await CreateAsync(owner, PostRequest(title: "Second"));

        Assert.Equal(HttpStatusCode.NoContent, (await PublishAsync(owner, first)).StatusCode);
        var full = await StatusAsync(owner);
        Assert.Equal(HttpStatusCode.Conflict, (await PublishAsync(owner, second)).StatusCode);

        // a closed post no longer counts
        await owner.PostAsync($"/JobPosts/{first}/close", null);
        Assert.Equal(HttpStatusCode.NoContent, (await PublishAsync(owner, second)).StatusCode);

        Assert.True(full.HasValidLicense);
        Assert.Equal(1, full.MaxActiveJobPosts);
        Assert.Equal(1, full.PublishedCount);
        Assert.False(full.CanPublish);
    }

    [Fact]
    public async Task ExpiredLicense_PublishIsRefused()
    {
        var (owner, companyId) = await NewPublishingOwnerAsync(_factory);
        var postId = await CreateAsync(owner, PostRequest());
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
            var license = await db.CompanyLicenses.IgnoreQueryFilters().SingleAsync(l => l.CompanyId == companyId);
            license.EndsAtUtc = DateTime.UtcNow.AddMinutes(-1);
            await db.SaveChangesAsync();
        }

        var response = await PublishAsync(owner, postId);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.False((await StatusAsync(owner)).HasValidLicense);
    }

    [Fact]
    public async Task BasicPlan_ShowsUsage()
    {
        var (owner, _) = await NewPublishingOwnerAsync(_factory);
        await PublishAsync(owner, await CreateAsync(owner, PostRequest(title: "First")));
        await PublishAsync(owner, await CreateAsync(owner, PostRequest(title: "Second")));
        await CreateAsync(owner, PostRequest(title: "Draft only"));

        var status = await StatusAsync(owner);

        Assert.True(status.CanPublish);
        Assert.Equal(5, status.MaxActiveJobPosts);
        Assert.Equal(2, status.PublishedCount);
        Assert.False(string.IsNullOrEmpty(status.PlanName));
        Assert.True(status.LicenseEndsAtUtc > DateTime.UtcNow);
    }
}
