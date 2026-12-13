using Market.Application.Common;
using Market.Application.Modules.Jobs.PipelineStages.Queries.List;
using Market.Domain.Entities.Companies;
using Market.Domain.Entities.Jobs;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using static Market.Tests.CompanyTests.CompanyTestHelper;
using static Market.Tests.JobTests.JobPostTestHelper;

namespace Market.Tests.JobTests.IntegrationTests;

/// <summary>
/// Pipeline stages of a job post (/JobPosts/{id}/stages): system stages, custom stages, order, roles and isolation.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class PipelineStagesIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public PipelineStagesIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private async Task<(HttpClient Owner, int CompanyId, int PostId)> NewPostAsync()
    {
        var (company, _) = await RegisterCompanyAsync(_factory.CreateClient());
        var owner = _factory.WithToken(company.AccessToken);
        var postId = await CreateAsync(owner, PostRequest());
        return (owner, company.CompanyId, postId);
    }

    private static async Task<List<ListPipelineStagesQueryDto>> StagesAsync(HttpClient client, int postId) =>
        (await client.GetFromJsonAsync<List<ListPipelineStagesQueryDto>>($"/JobPosts/{postId}/stages"))!;

    private static async Task<int> AddAsync(HttpClient client, int postId, string name)
    {
        var response = await client.PostAsJsonAsync($"/JobPosts/{postId}/stages", new { Name = name });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<Dictionary<string, int>>())!["id"];
    }

    private static string[] Names(IEnumerable<ListPipelineStagesQueryDto> stages) => stages.Select(s => s.Name).ToArray();

    [Fact]
    public async Task NewPost_HasTheThreeSystemStages()
    {
        var (owner, _, postId) = await NewPostAsync();

        var stages = await StagesAsync(owner, postId);

        Assert.Equal(["Applied", "Hired", "Rejected"], Names(stages));
        Assert.Equal([1, 2, 3], stages.Select(s => s.SortOrder));
        Assert.All(stages, s => Assert.True(s.IsSystem));
    }

    [Fact]
    public async Task AddedStages_GoBetweenAppliedAndHired()
    {
        var (owner, _, postId) = await NewPostAsync();

        await AddAsync(owner, postId, "Screening");
        await AddAsync(owner, postId, "  Interview  ");

        var stages = await StagesAsync(owner, postId);
        Assert.Equal(["Applied", "Screening", "Interview", "Hired", "Rejected"], Names(stages));
        Assert.Equal([1, 2, 3, 4, 5], stages.Select(s => s.SortOrder));
        Assert.Equal(PipelineStageType.Custom, stages[1].StageType);
    }

    [Fact]
    public async Task Add_DuplicateNameOrEmptyName_IsRejected()
    {
        var (owner, _, postId) = await NewPostAsync();
        await AddAsync(owner, postId, "Interview");

        var duplicate = await owner.PostAsJsonAsync($"/JobPosts/{postId}/stages", new { Name = "INTERVIEW" });
        var systemName = await owner.PostAsJsonAsync($"/JobPosts/{postId}/stages", new { Name = "hired" });
        var empty = await owner.PostAsJsonAsync($"/JobPosts/{postId}/stages", new { Name = "   " });

        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, systemName.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, empty.StatusCode);
    }

    [Fact]
    public async Task Add_MoreThanTheLimit_Returns409()
    {
        var (owner, _, postId) = await NewPostAsync();
        for (var i = 1; i <= PipelineStageEntity.Constraints.MaxCustomStages; i++)
            await AddAsync(owner, postId, $"Stage {i}");

        var response = await owner.PostAsJsonAsync($"/JobPosts/{postId}/stages", new { Name = "One too many" });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Rename_ChangesCustomStage_ButNotASystemOne()
    {
        var (owner, _, postId) = await NewPostAsync();
        var id = await AddAsync(owner, postId, "Interview");
        var applied = (await StagesAsync(owner, postId)).First(s => s.StageType == PipelineStageType.Applied);

        var renamed = await owner.PutAsJsonAsync($"/JobPosts/{postId}/stages/{id}", new { Name = "Technical interview" });
        var system = await owner.PutAsJsonAsync($"/JobPosts/{postId}/stages/{applied.Id}", new { Name = "New" });

        Assert.Equal(HttpStatusCode.NoContent, renamed.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, system.StatusCode);
        Assert.Contains("Technical interview", Names(await StagesAsync(owner, postId)));
    }

    [Fact]
    public async Task Delete_RemovesCustomStageAndClosesTheGap_ButNotASystemOne()
    {
        var (owner, _, postId) = await NewPostAsync();
        var first = await AddAsync(owner, postId, "Screening");
        await AddAsync(owner, postId, "Interview");
        var hired = (await StagesAsync(owner, postId)).First(s => s.StageType == PipelineStageType.Hired);

        var deleted = await owner.DeleteAsync($"/JobPosts/{postId}/stages/{first}");
        var system = await owner.DeleteAsync($"/JobPosts/{postId}/stages/{hired.Id}");

        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, system.StatusCode);
        var stages = await StagesAsync(owner, postId);
        Assert.Equal(["Applied", "Interview", "Hired", "Rejected"], Names(stages));
        Assert.Equal([1, 2, 3, 4], stages.Select(s => s.SortOrder));
    }

    [Fact]
    public async Task Reorder_ChangesOrderOfCustomStages_AndRejectsAnOutdatedList()
    {
        var (owner, _, postId) = await NewPostAsync();
        var a = await AddAsync(owner, postId, "Screening");
        var b = await AddAsync(owner, postId, "Interview");
        var c = await AddAsync(owner, postId, "Offer");

        var ok = await owner.PutAsJsonAsync($"/JobPosts/{postId}/stages/order", new { StageIds = new[] { c, a, b } });
        var missing = await owner.PutAsJsonAsync($"/JobPosts/{postId}/stages/order", new { StageIds = new[] { a, b } });
        var twice = await owner.PutAsJsonAsync($"/JobPosts/{postId}/stages/order", new { StageIds = new[] { a, a, b } });

        Assert.Equal(HttpStatusCode.NoContent, ok.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, missing.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, twice.StatusCode);
        Assert.Equal(["Applied", "Offer", "Screening", "Interview", "Hired", "Rejected"], Names(await StagesAsync(owner, postId)));
    }

    [Fact]
    public async Task ClosedPost_StagesCannotBeChanged()
    {
        var (owner, _, postId) = await NewPostAsync();
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
            var post = await db.JobPosts.IgnoreQueryFilters().SingleAsync(p => p.Id == postId);
            post.Status = JobPostStatus.Closed;
            await db.SaveChangesAsync();
        }

        var response = await owner.PostAsJsonAsync($"/JobPosts/{postId}/stages", new { Name = "Interview" });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(3, (await StagesAsync(owner, postId)).Count);
    }

    [Fact]
    public async Task Viewer_CanReadButNotChange()
    {
        var (owner, companyId, postId) = await NewPostAsync();
        var id = await AddAsync(owner, postId, "Interview");

        var client = _factory.CreateClient();
        var (userId, email) = await RegisterUserAsync(client);
        await AddMemberAsync(_factory.Services, companyId, userId, CompanyRole.Viewer);
        var viewer = _factory.WithToken((await LoginAsync(client, email)).AccessToken);

        Assert.Equal(4, (await StagesAsync(viewer, postId)).Count);
        Assert.Equal(HttpStatusCode.Forbidden,
            (await viewer.PostAsJsonAsync($"/JobPosts/{postId}/stages", new { Name = "Offer" })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden,
            (await viewer.PutAsJsonAsync($"/JobPosts/{postId}/stages/{id}", new { Name = "Offer" })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await viewer.DeleteAsync($"/JobPosts/{postId}/stages/{id}")).StatusCode);
    }

    [Fact]
    public async Task OtherCompany_GetsNotFound()
    {
        var (_, _, postId) = await NewPostAsync();
        var (other, _, _) = await NewPostAsync();

        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync($"/JobPosts/{postId}/stages")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await other.PostAsJsonAsync($"/JobPosts/{postId}/stages", new { Name = "Interview" })).StatusCode);
    }
}
