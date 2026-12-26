using Market.Application.Modules.Companies.Dashboard.Queries.Get;
using System.Net;
using System.Net.Http.Json;
using static Market.Tests.ApplicationTests.ApplicationTestHelper;

namespace Market.Tests.CompanyTests.IntegrationTests;

/// <summary>Company dashboard (/Companies/dashboard): counts of the active company only.</summary>
[Collection(IntegrationTestCollection.Name)]
public class CompanyDashboardIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public CompanyDashboardIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Dashboard_CountsPostsApplicationsHiresAndShowsTheLicense()
    {
        var (owner, _, postId, token) = await PublishedPostAsync(_factory);
        for (var i = 0; i < 2; i++)
            await ApplyAsync(_factory.CreateClient(), token, Form(email: $"amer.{Guid.NewGuid():N}@example.com"));
        var board = (await owner.GetFromJsonAsync<Market.Application.Modules.Applications.Board.Queries.GetBoard.GetJobBoardQueryDto>($"/JobPosts/{postId}/board"))!;
        var first = board.Columns.SelectMany(c => c.Cards).First().ApplicationId;
        Assert.Equal(HttpStatusCode.OK, (await owner.PostAsync($"/Applications/{first}/hire", null)).StatusCode);

        var dashboard = (await owner.GetFromJsonAsync<GetCompanyDashboardQueryDto>("/Companies/dashboard"))!;

        Assert.Equal(2, dashboard.NewApplicationsLast7Days);
        Assert.Equal(1, dashboard.AppliedCount);
        Assert.Equal(1, dashboard.HiredCount);
        Assert.Equal(0, dashboard.RejectedCount);
        Assert.NotNull(dashboard.AverageDaysToHire);
        Assert.NotNull(dashboard.LicensePlanName);
        Assert.NotNull(dashboard.LicenseEndsAtUtc);
    }

    [Fact]
    public async Task Dashboard_DoesNotCountAnotherCompany()
    {
        await ApplicationAsync(_factory);
        var (otherOwner, _, _, _) = await PublishedPostAsync(_factory);

        var dashboard = (await otherOwner.GetFromJsonAsync<GetCompanyDashboardQueryDto>("/Companies/dashboard"))!;

        Assert.Equal(1, dashboard.OpenJobPosts);
        Assert.Equal(0, dashboard.NewApplicationsLast7Days);
        Assert.Null(dashboard.AverageDaysToHire);
    }
}
