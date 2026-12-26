using Market.Application.Modules.Applications.Decision.Commands.Decide;
using Market.Application.Modules.Jobs.JobPosts.Queries.GetById;
using Market.Domain.Entities.Jobs;
using Market.Tests.JobTests;
using System.Net;
using System.Net.Http.Json;
using static Market.Tests.ApplicationTests.ApplicationTestHelper;

namespace Market.Tests.ApplicationTests.IntegrationTests;

/// <summary>#30: the hire that fills the last open position closes the job post.</summary>
[Collection(IntegrationTestCollection.Name)]
public class AutoCloseJobPostIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public AutoCloseJobPostIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    /// <summary>Published post with two positions and three applications; returns the owner, the post and the application ids.</summary>
    private async Task<(HttpClient Owner, int PostId, List<int> Applications)> PostWithTwoPositionsAsync()
    {
        var (owner, _) = await JobPostTestHelper.NewPublishingOwnerAsync(_factory);
        var postId = await JobPostTestHelper.CreateAsync(owner, JobPostTestHelper.PostRequest(openPositions: 2));
        Assert.Equal(HttpStatusCode.NoContent, (await owner.PostAsync($"/JobPosts/{postId}/publish", null)).StatusCode);
        var token = (await owner.GetFromJsonAsync<GetJobPostByIdQueryDto>($"/JobPosts/{postId}"))!.PublicToken;

        for (var i = 0; i < 3; i++)
        {
            var form = Form(email: $"amar.{Guid.NewGuid():N}@example.com");
            Assert.Equal(HttpStatusCode.Created, (await ApplyAsync(_factory.CreateClient(), token, form)).StatusCode);
        }

        var board = (await owner.GetFromJsonAsync<Market.Application.Modules.Applications.Board.Queries.GetBoard.GetJobBoardQueryDto>($"/JobPosts/{postId}/board"))!;
        var ids = board.Columns.Single(c => c.StageType == PipelineStageType.Applied).Cards.Select(c => c.ApplicationId).ToList();
        return (owner, postId, ids);
    }

    private static async Task<DecideApplicationCommandDto> HireAsync(HttpClient owner, int applicationId)
    {
        var response = await owner.PostAsync($"/Applications/{applicationId}/hire", null);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<DecideApplicationCommandDto>())!;
    }

    [Fact]
    public async Task LastHire_ClosesThePost_RejectAndEarlierHiresDoNot()
    {
        var (owner, postId, apps) = await PostWithTwoPositionsAsync();

        Assert.Equal(HttpStatusCode.NoContent, (await owner.PostAsync($"/Applications/{apps[0]}/reject", null)).StatusCode);
        var first = await HireAsync(owner, apps[1]);
        var afterFirst = (await owner.GetFromJsonAsync<GetJobPostByIdQueryDto>($"/JobPosts/{postId}"))!;
        var second = await HireAsync(owner, apps[2]);
        var afterSecond = (await owner.GetFromJsonAsync<GetJobPostByIdQueryDto>($"/JobPosts/{postId}"))!;

        Assert.False(first.JobPostClosed);
        Assert.Equal(JobPostStatus.Published, afterFirst.Status);
        Assert.True(second.JobPostClosed);
        Assert.Equal(JobPostStatus.Closed, afterSecond.Status);
        Assert.NotNull(afterSecond.ClosedAtUtc);
    }
}
