using Market.Application.Modules.Applications.Details.Queries.GetById;
using Market.Application.Modules.Applications.History.Queries.List;
using Market.Application.Modules.Applications.Board.Queries.GetBoard;
using Market.Domain.Entities.Companies;
using Market.Domain.Entities.Jobs;
using System.Net;
using System.Net.Http.Json;
using static Market.Tests.ApplicationTests.ApplicationTestHelper;

namespace Market.Tests.ApplicationTests.IntegrationTests;

/// <summary>
/// Hire and reject (/Applications/{id}/hire, /reject): final stage, history row, email from the company template,
/// and a decision cannot be changed by another decision or by the board.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class DecideApplicationIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public DecideApplicationIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private static Dictionary<string, string?> WithEmail(string email) => new() { ["Email"] = email };

    private static string NewEmail() => $"armin.{Guid.NewGuid():N}@example.com";

    [Fact]
    public async Task Hire_MovesToHired_AddsHistory_AndSendsTheEmail()
    {
        var email = NewEmail();
        var (owner, _, id) = await ApplicationAsync(_factory, WithEmail(email));

        var response = await owner.PostAsync($"/Applications/{id}/hire", null);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var app = (await owner.GetFromJsonAsync<GetApplicationByIdQueryDto>($"/Applications/{id}"))!;
        Assert.Equal(PipelineStageType.Hired, app.CurrentStageType);
        var history = (await owner.GetFromJsonAsync<List<ListStageHistoryQueryDto>>($"/Applications/{id}/history"))!;
        Assert.Equal(PipelineStageType.Hired, history[^1].ToStageType);
        Assert.NotNull(history[^1].ChangedByName);

        var sent = _factory.Emails.SentTo(email);
        Assert.Equal(2, sent.Count); // confirmation + decision
        Assert.Equal("Odluka o prijavi na oglas Senior .NET developer", sent[1].Subject);
        Assert.Contains("Izabrani ste za posao Senior .NET developer.", sent[1].HtmlBody);
    }

    [Fact]
    public async Task Reject_SendsTheRejectionEmail_AndTheDecisionIsFinal()
    {
        var email = NewEmail();
        var (owner, _, id) = await ApplicationAsync(_factory, WithEmail(email));

        Assert.Equal(HttpStatusCode.NoContent, (await owner.PostAsync($"/Applications/{id}/reject", null)).StatusCode);
        var again = await owner.PostAsync($"/Applications/{id}/hire", null);

        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Contains("Zahvaljujemo na prijavi na oglas Senior .NET developer.", _factory.Emails.SentTo(email)[1].HtmlBody);
        Assert.Equal(2, _factory.Emails.SentTo(email).Count);
    }

    [Fact]
    public async Task DecidedApplication_CannotBeMovedOnTheBoard()
    {
        var (owner, _, id) = await ApplicationAsync(_factory);
        var app = (await owner.GetFromJsonAsync<GetApplicationByIdQueryDto>($"/Applications/{id}"))!;
        var board = (await owner.GetFromJsonAsync<GetJobBoardQueryDto>($"/JobPosts/{app.JobPostId}/board"))!;
        var applied = board.Columns.Single(c => c.StageType == PipelineStageType.Applied).StageId;
        await owner.PostAsync($"/Applications/{id}/reject", null);

        var move = await owner.PutAsJsonAsync($"/Applications/{id}/stage", new { StageId = applied });

        Assert.Equal(HttpStatusCode.Conflict, move.StatusCode);
    }

    [Fact]
    public async Task Viewer_AndAnotherCompany_CannotDecide()
    {
        var (_, companyId, id) = await ApplicationAsync(_factory);
        var viewer = await MemberAsync(_factory, companyId, CompanyRole.Viewer);
        var (otherOwner, _, _) = await ApplicationAsync(_factory);

        Assert.Equal(HttpStatusCode.Forbidden, (await viewer.PostAsync($"/Applications/{id}/hire", null)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await otherOwner.PostAsync($"/Applications/{id}/hire", null)).StatusCode);
    }
}
