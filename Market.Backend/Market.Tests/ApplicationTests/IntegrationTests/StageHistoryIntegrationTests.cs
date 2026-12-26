using Market.Application.Modules.Applications.Board.Queries.GetBoard;
using Market.Application.Modules.Applications.History.Queries.List;
using Market.Domain.Entities.Jobs;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using static Market.Tests.ApplicationTests.ApplicationTestHelper;

namespace Market.Tests.ApplicationTests.IntegrationTests;

/// <summary>
/// Stage history (/Applications/{id}/history): the application itself is the first row,
/// every move on the board adds a row with the member and the time.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class StageHistoryIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public StageHistoryIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private static async Task<List<ListStageHistoryQueryDto>> HistoryAsync(HttpClient client, int applicationId) =>
        (await client.GetFromJsonAsync<List<ListStageHistoryQueryDto>>($"/Applications/{applicationId}/history"))!;

    private async Task<int> PostIdAsync(int applicationId)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        return await db.Applications.IgnoreQueryFilters().Where(a => a.Id == applicationId).Select(a => a.JobPostId!.Value).SingleAsync();
    }

    [Fact]
    public async Task Application_StartsTheHistory_AndEveryMoveAddsARow()
    {
        var (owner, _, id) = await ApplicationAsync(_factory);
        var postId = await PostIdAsync(id);
        var interview = await owner.PostAsJsonAsync($"/JobPosts/{postId}/stages", new { Name = "Interview" });
        Assert.Equal(HttpStatusCode.Created, interview.StatusCode);
        var board = (await owner.GetFromJsonAsync<GetJobBoardQueryDto>($"/JobPosts/{postId}/board"))!;
        var applied = board.Columns.Single(c => c.StageType == PipelineStageType.Applied).StageId;
        var custom = board.Columns.Single(c => c.StageType == PipelineStageType.Custom).StageId;

        var first = await HistoryAsync(owner, id);
        await owner.PutAsJsonAsync($"/Applications/{id}/stage", new { StageId = custom });
        await owner.PutAsJsonAsync($"/Applications/{id}/stage", new { StageId = applied });
        var history = await HistoryAsync(owner, id);

        var start = Assert.Single(first);
        Assert.Null(start.FromStageName);
        Assert.Null(start.ChangedByName);
        Assert.Equal(PipelineStageType.Applied, start.ToStageType);

        Assert.Equal(3, history.Count);
        Assert.Equal("Interview", history[1].ToStageName);
        Assert.Equal(PipelineStageType.Applied, history[1].FromStageType);
        Assert.NotNull(history[1].ChangedByName);
        Assert.Equal("Interview", history[2].FromStageName);

        // a deleted custom stage keeps its name in the history
        Assert.Equal(HttpStatusCode.NoContent, (await owner.DeleteAsync($"/JobPosts/{postId}/stages/{custom}")).StatusCode);
        Assert.Equal("Interview", (await HistoryAsync(owner, id))[1].ToStageName);
    }

    [Fact]
    public async Task AnotherCompany_GetsNotFound()
    {
        var (_, _, id) = await ApplicationAsync(_factory);
        var (otherOwner, _, _) = await ApplicationAsync(_factory);

        Assert.Equal(HttpStatusCode.NotFound, (await otherOwner.GetAsync($"/Applications/{id}/history")).StatusCode);
    }

    [Fact]
    public async Task StageWithApplications_CannotBeDeleted()
    {
        var (owner, _, id) = await ApplicationAsync(_factory);
        var postId = await PostIdAsync(id);
        await owner.PostAsJsonAsync($"/JobPosts/{postId}/stages", new { Name = "Interview" });
        var board = (await owner.GetFromJsonAsync<GetJobBoardQueryDto>($"/JobPosts/{postId}/board"))!;
        var applied = board.Columns.Single(c => c.StageType == PipelineStageType.Applied).StageId;
        var custom = board.Columns.Single(c => c.StageType == PipelineStageType.Custom).StageId;
        await owner.PutAsJsonAsync($"/Applications/{id}/stage", new { StageId = custom });

        var blocked = await owner.DeleteAsync($"/JobPosts/{postId}/stages/{custom}");
        await owner.PutAsJsonAsync($"/Applications/{id}/stage", new { StageId = applied });
        var allowed = await owner.DeleteAsync($"/JobPosts/{postId}/stages/{custom}");

        Assert.Equal(HttpStatusCode.Conflict, blocked.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, allowed.StatusCode);
    }
}
