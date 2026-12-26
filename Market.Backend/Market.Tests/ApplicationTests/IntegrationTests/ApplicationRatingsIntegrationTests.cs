using Market.Application.Modules.Applications.Ratings.Queries.Summary;
using Market.Domain.Entities.Companies;
using System.Net;
using System.Net.Http.Json;
using static Market.Tests.ApplicationTests.ApplicationTestHelper;

namespace Market.Tests.ApplicationTests.IntegrationTests;

/// <summary>
/// Ratings 1 to 5: one per member and application (a new score replaces the old one), average for everyone,
/// Viewer only reads, other companies see nothing.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class ApplicationRatingsIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public ApplicationRatingsIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private static Task<HttpResponseMessage> RateAsync(HttpClient client, int applicationId, int score) =>
        client.PutAsJsonAsync($"/Applications/{applicationId}/rating", new { Score = score });

    private static async Task<GetApplicationRatingsQueryDto> RatingsAsync(HttpClient client, int applicationId) =>
        (await client.GetFromJsonAsync<GetApplicationRatingsQueryDto>($"/Applications/{applicationId}/ratings"))!;

    [Fact]
    public async Task Average_OfAllMembers_AndOwnScore()
    {
        var (owner, companyId, id) = await ApplicationAsync(_factory);
        var recruiter = await MemberAsync(_factory, companyId, CompanyRole.Recruiter);
        var viewer = await MemberAsync(_factory, companyId, CompanyRole.Viewer);

        Assert.Null((await RatingsAsync(viewer, id)).Average);

        Assert.Equal(HttpStatusCode.NoContent, (await RateAsync(owner, id, 5)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await RateAsync(recruiter, id, 3)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await RateAsync(recruiter, id, 4)).StatusCode);

        var forRecruiter = await RatingsAsync(recruiter, id);
        var forViewer = await RatingsAsync(viewer, id);
        Assert.Equal(4.5m, forRecruiter.Average);
        Assert.Equal(2, forRecruiter.Count);
        Assert.Equal(4, forRecruiter.MyScore);
        Assert.Null(forViewer.MyScore);
    }

    [Fact]
    public async Task ScoreOutsideOneToFive_IsRefused_AndViewerCannotRate()
    {
        var (owner, companyId, id) = await ApplicationAsync(_factory);
        var viewer = await MemberAsync(_factory, companyId, CompanyRole.Viewer);

        Assert.Equal(HttpStatusCode.BadRequest, (await RateAsync(owner, id, 0)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await RateAsync(owner, id, 6)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await RateAsync(viewer, id, 3)).StatusCode);
        Assert.Equal(0, (await RatingsAsync(owner, id)).Count);
    }

    [Fact]
    public async Task AnotherCompany_CannotRateOrRead()
    {
        var (_, _, id) = await ApplicationAsync(_factory);
        var (otherOwner, _, _) = await ApplicationAsync(_factory);

        Assert.Equal(HttpStatusCode.NotFound, (await RateAsync(otherOwner, id, 5)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await otherOwner.GetAsync($"/Applications/{id}/ratings")).StatusCode);
    }
}
