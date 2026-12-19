using Market.Application.Common;
using Market.Application.Modules.Jobs.JobPosts.Queries.GetById;
using Market.Application.Modules.Jobs.JobPosts.Queries.List;
using Market.Domain.Entities.Companies;
using Market.Domain.Entities.Jobs;
using Market.Shared.Dtos;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using static Market.Tests.CompanyTests.CompanyTestHelper;
using static Market.Tests.JobTests.JobPostTestHelper;

namespace Market.Tests.JobTests.IntegrationTests;

/// <summary>
/// Life of a job post: Draft → Published → Closed → Archived (/JobPosts/{id}/publish, /close, /archive).
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class JobPostStatusIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public JobPostStatusIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private async Task<(HttpClient Owner, int CompanyId, int PostId)> NewDraftAsync()
    {
        var (owner, companyId) = await NewPublishingOwnerAsync(_factory);
        var postId = await CreateAsync(owner, PostRequest());
        return (owner, companyId, postId);
    }

    private static Task<HttpResponseMessage> ActionAsync(HttpClient client, int postId, string action) =>
        client.PostAsync($"/JobPosts/{postId}/{action}", null);

    private static async Task<GetJobPostByIdQueryDto> GetAsync(HttpClient client, int postId) =>
        (await client.GetFromJsonAsync<GetJobPostByIdQueryDto>($"/JobPosts/{postId}"))!;

    [Fact]
    public async Task Publish_Close_Archive_FollowTheLifeOfAPost()
    {
        var (owner, _, postId) = await NewDraftAsync();

        Assert.Equal(HttpStatusCode.NoContent, (await ActionAsync(owner, postId, "publish")).StatusCode);
        var published = await GetAsync(owner, postId);
        Assert.Equal(JobPostStatus.Published, published.Status);
        Assert.NotNull(published.PublishedAtUtc);
        Assert.NotEqual(Guid.Empty, published.PublicToken);

        Assert.Equal(HttpStatusCode.NoContent, (await ActionAsync(owner, postId, "close")).StatusCode);
        var closed = await GetAsync(owner, postId);
        Assert.Equal(JobPostStatus.Closed, closed.Status);
        Assert.NotNull(closed.ClosedAtUtc);

        Assert.Equal(HttpStatusCode.NoContent, (await ActionAsync(owner, postId, "archive")).StatusCode);
        Assert.Equal(JobPostStatus.Archived, (await GetAsync(owner, postId)).Status);

        // archived posts are left out of the default list
        var list = await owner.GetFromJsonAsync<PageResult<ListJobPostsQueryDto>>("/JobPosts");
        var archived = await owner.GetFromJsonAsync<PageResult<ListJobPostsQueryDto>>($"/JobPosts?status={(int)JobPostStatus.Archived}");
        Assert.DoesNotContain(list!.Items, p => p.Id == postId);
        Assert.Contains(archived!.Items, p => p.Id == postId);
    }

    [Fact]
    public async Task StepsOutOfOrder_Return409()
    {
        var (owner, _, postId) = await NewDraftAsync();

        Assert.Equal(HttpStatusCode.Conflict, (await ActionAsync(owner, postId, "close")).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await ActionAsync(owner, postId, "archive")).StatusCode);

        await ActionAsync(owner, postId, "publish");
        Assert.Equal(HttpStatusCode.Conflict, (await ActionAsync(owner, postId, "publish")).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await ActionAsync(owner, postId, "archive")).StatusCode);
        Assert.Equal(JobPostStatus.Published, (await GetAsync(owner, postId)).Status);
    }

    [Fact]
    public async Task Publish_AfterTheDeadline_Returns409()
    {
        var (owner, _, postId) = await NewDraftAsync();
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
            var post = await db.JobPosts.IgnoreQueryFilters().SingleAsync(p => p.Id == postId);
            post.ApplicationDeadlineUtc = DateTime.UtcNow.AddMinutes(-1);
            await db.SaveChangesAsync();
        }

        var response = await ActionAsync(owner, postId, "publish");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(JobPostStatus.Draft, (await GetAsync(owner, postId)).Status);
    }

    [Fact]
    public async Task Viewer_CannotChangeTheStatus_AndOtherCompanyGetsNotFound()
    {
        var (_, companyId, postId) = await NewDraftAsync();

        var client = _factory.CreateClient();
        var (userId, email) = await RegisterUserAsync(client);
        await AddMemberAsync(_factory.Services, companyId, userId, CompanyRole.Viewer);
        var viewer = _factory.WithToken((await LoginAsync(client, email)).AccessToken);
        var (other, _, _) = await NewDraftAsync();

        Assert.Equal(HttpStatusCode.Forbidden, (await ActionAsync(viewer, postId, "publish")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await ActionAsync(other, postId, "publish")).StatusCode);
    }
}
