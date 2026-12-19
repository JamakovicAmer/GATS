using Market.Application.Modules.Applications.Board.Queries.GetBoard;
using Market.Domain.Entities.Companies;
using Market.Domain.Entities.Jobs;
using System.Net;
using System.Net.Http.Json;
using static Market.Tests.ApplicationTests.ApplicationTestHelper;
using static Market.Tests.CompanyTests.CompanyTestHelper;

namespace Market.Tests.ApplicationTests.IntegrationTests;

/// <summary>
/// Kanban board of a job post (/JobPosts/{id}/board) and moving applications (/Applications/{id}/stage).
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class JobBoardIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public JobBoardIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    /// <summary>A published post with one custom stage and two applications.</summary>
    private async Task<(HttpClient Owner, int CompanyId, int PostId)> BoardWithApplicationsAsync()
    {
        var (owner, companyId, postId, token) = await PublishedPostAsync(_factory);
        var add = await owner.PostAsJsonAsync($"/JobPosts/{postId}/stages", new { Name = "Interview" });
        Assert.Equal(HttpStatusCode.Created, add.StatusCode);

        var anonymous = _factory.CreateClient();
        Assert.Equal(HttpStatusCode.Created, (await ApplyAsync(anonymous, token, Form(email: "amer.jamakovic@example.com"))).StatusCode);
        Assert.Equal(HttpStatusCode.Created, (await ApplyAsync(anonymous, token, Form(
            email: "amar.buza@example.com",
            overrides: new() { ["FirstName"] = "Amar", ["LastName"] = "Buza" }))).StatusCode);

        return (owner, companyId, postId);
    }

    private static async Task<GetJobBoardQueryDto> BoardAsync(HttpClient client, int postId) =>
        (await client.GetFromJsonAsync<GetJobBoardQueryDto>($"/JobPosts/{postId}/board"))!;

    private static Task<HttpResponseMessage> MoveAsync(HttpClient client, int applicationId, int stageId) =>
        client.PutAsJsonAsync($"/Applications/{applicationId}/stage", new { StageId = stageId });

    [Fact]
    public async Task Board_ShowsAllStages_WithNewApplicationsInApplied()
    {
        var (owner, _, postId) = await BoardWithApplicationsAsync();

        var board = await BoardAsync(owner, postId);

        Assert.Equal(
            [PipelineStageType.Applied, PipelineStageType.Custom, PipelineStageType.Hired, PipelineStageType.Rejected],
            board.Columns.Select(c => c.StageType));
        Assert.Equal(["Amer Jamakovic", "Amar Buza"], board.Columns[0].Cards.Select(c => c.ApplicantName));
        Assert.All(board.Columns.Skip(1), c => Assert.Empty(c.Cards));
    }

    [Fact]
    public async Task Move_ToCustomStageAndBack()
    {
        var (owner, _, postId) = await BoardWithApplicationsAsync();
        var board = await BoardAsync(owner, postId);
        var card = board.Columns[0].Cards[0];
        var interview = board.Columns[1].StageId;

        Assert.Equal(HttpStatusCode.NoContent, (await MoveAsync(owner, card.ApplicationId, interview)).StatusCode);
        var moved = await BoardAsync(owner, postId);
        Assert.Single(moved.Columns[0].Cards);
        Assert.Equal(card.ApplicationId, moved.Columns[1].Cards.Single().ApplicationId);

        Assert.Equal(HttpStatusCode.NoContent, (await MoveAsync(owner, card.ApplicationId, board.Columns[0].StageId)).StatusCode);
        Assert.Equal(2, (await BoardAsync(owner, postId)).Columns[0].Cards.Count);
    }

    [Fact]
    public async Task Move_ToHiredOrRejectedOrAnotherPostsStage_IsRefused()
    {
        var (owner, _, postId) = await BoardWithApplicationsAsync();
        var (otherOwner, _, otherPostId) = await BoardWithApplicationsAsync();
        var board = await BoardAsync(owner, postId);
        var card = board.Columns[0].Cards[0];
        var otherStage = (await BoardAsync(otherOwner, otherPostId)).Columns[1].StageId;

        Assert.Equal(HttpStatusCode.Conflict, (await MoveAsync(owner, card.ApplicationId, board.Columns[2].StageId)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await MoveAsync(owner, card.ApplicationId, board.Columns[3].StageId)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await MoveAsync(owner, card.ApplicationId, otherStage)).StatusCode);
    }

    [Fact]
    public async Task Viewer_SeesTheBoardButCannotMove_AndOtherCompanyGetsNotFound()
    {
        var (owner, companyId, postId) = await BoardWithApplicationsAsync();
        var (other, _, _) = await BoardWithApplicationsAsync();
        var board = await BoardAsync(owner, postId);

        var client = _factory.CreateClient();
        var (userId, email) = await RegisterUserAsync(client);
        await AddMemberAsync(_factory.Services, companyId, userId, CompanyRole.Viewer);
        var viewer = _factory.WithToken((await LoginAsync(client, email)).AccessToken);

        Assert.Equal(2, (await BoardAsync(viewer, postId)).Columns[0].Cards.Count);
        Assert.Equal(HttpStatusCode.Forbidden,
            (await MoveAsync(viewer, board.Columns[0].Cards[0].ApplicationId, board.Columns[1].StageId)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync($"/JobPosts/{postId}/board")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await MoveAsync(other, board.Columns[0].Cards[0].ApplicationId, board.Columns[1].StageId)).StatusCode);
    }
}
