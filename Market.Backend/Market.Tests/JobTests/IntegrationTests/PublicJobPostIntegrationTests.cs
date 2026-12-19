using Market.Application.Common;
using Market.Application.Modules.Jobs.JobPosts.Queries.GetById;
using Market.Application.Modules.Jobs.Public.Queries.GetByToken;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using static Market.Tests.JobTests.JobPostTestHelper;

namespace Market.Tests.JobTests.IntegrationTests;

/// <summary>
/// Public job page (/public/jobs/{token}): anonymous, only open posts, no internal data.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class PublicJobPostIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public PublicJobPostIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    /// <summary>Creates a post (published or not) and returns the owner, the company and the public token.</summary>
    private async Task<(HttpClient Owner, int CompanyId, int PostId, Guid Token)> NewPostAsync(
        bool publish = true, object? request = null)
    {
        var (owner, companyId) = await NewPublishingOwnerAsync(_factory);
        var postId = await CreateAsync(owner, request ?? PostRequest());
        if (publish)
            Assert.Equal(HttpStatusCode.NoContent, (await owner.PostAsync($"/JobPosts/{postId}/publish", null)).StatusCode);

        var post = await owner.GetFromJsonAsync<GetJobPostByIdQueryDto>($"/JobPosts/{postId}");
        return (owner, companyId, postId, post!.PublicToken);
    }

    private async Task UpdateDbAsync(Func<DatabaseContext, Task> change)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        await change(db);
        await db.SaveChangesAsync();
    }

    [Fact]
    public async Task PublishedPost_IsVisibleWithoutLogin()
    {
        var (_, _, _, token) = await NewPostAsync();
        var anonymous = _factory.CreateClient();

        var post = await anonymous.GetFromJsonAsync<GetPublicJobPostQueryDto>($"/public/jobs/{token}");

        Assert.Equal("Senior .NET developer", post!.Title);
        Assert.Equal(3000m, post.SalaryMin);
        Assert.Equal("BAM", post.SalaryCurrencyCode);
        Assert.False(string.IsNullOrEmpty(post.Company.Name));
        Assert.False(string.IsNullOrEmpty(post.CityName));
    }

    [Fact]
    public async Task HiddenSalary_IsNotSent()
    {
        var (owner, _, postId, token) = await NewPostAsync(publish: false);
        await UpdateDbAsync(async db =>
            (await db.JobPosts.IgnoreQueryFilters().SingleAsync(p => p.Id == postId)).IsSalaryPublic = false);
        await owner.PostAsync($"/JobPosts/{postId}/publish", null);

        var post = await _factory.CreateClient().GetFromJsonAsync<GetPublicJobPostQueryDto>($"/public/jobs/{token}");

        Assert.Null(post!.SalaryMin);
        Assert.Null(post.SalaryMax);
        Assert.Null(post.SalaryCurrencyCode);
    }

    [Fact]
    public async Task DraftClosedOrUnknown_ReturnNotFound()
    {
        var (_, _, _, draftToken) = await NewPostAsync(publish: false);
        var (owner, _, closedId, closedToken) = await NewPostAsync();
        await owner.PostAsync($"/JobPosts/{closedId}/close", null);
        var anonymous = _factory.CreateClient();

        Assert.Equal(HttpStatusCode.NotFound, (await anonymous.GetAsync($"/public/jobs/{draftToken}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await anonymous.GetAsync($"/public/jobs/{closedToken}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await anonymous.GetAsync($"/public/jobs/{Guid.NewGuid()}")).StatusCode);
    }

    [Fact]
    public async Task PassedDeadline_ReturnsNotFound()
    {
        var (_, _, postId, token) = await NewPostAsync();
        await UpdateDbAsync(async db =>
            (await db.JobPosts.IgnoreQueryFilters().SingleAsync(p => p.Id == postId)).ApplicationDeadlineUtc =
                DateTime.UtcNow.AddMinutes(-1));

        var response = await _factory.CreateClient().GetAsync($"/public/jobs/{token}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ExpiredLicense_HidesThePost()
    {
        var (_, companyId, _, token) = await NewPostAsync();
        var anonymous = _factory.CreateClient();
        Assert.Equal(HttpStatusCode.OK, (await anonymous.GetAsync($"/public/jobs/{token}")).StatusCode);

        await UpdateDbAsync(async db =>
            (await db.CompanyLicenses.IgnoreQueryFilters().SingleAsync(l => l.CompanyId == companyId)).EndsAtUtc =
                DateTime.UtcNow.AddMinutes(-1));

        Assert.Equal(HttpStatusCode.NotFound, (await anonymous.GetAsync($"/public/jobs/{token}")).StatusCode);
    }
}
