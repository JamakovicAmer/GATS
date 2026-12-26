using Market.Application.Modules.Applications.Details.Queries.GetById;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using static Market.Tests.ApplicationTests.ApplicationTestHelper;

namespace Market.Tests.ApplicationTests.IntegrationTests;

/// <summary>
/// Application details (/Applications/{id}) and the CV download (/Applications/{id}/cv): members only, per company.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class ApplicationDetailsIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public ApplicationDetailsIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    /// <summary>A published post with one application; returns the owner and the application id.</summary>
    private async Task<(HttpClient Owner, int ApplicationId)> ApplicationAsync()
    {
        var (owner, _, postId, token) = await PublishedPostAsync(_factory);
        Assert.Equal(HttpStatusCode.Created, (await ApplyAsync(_factory.CreateClient(), token, Form())).StatusCode);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        var id = await db.Applications.IgnoreQueryFilters().Where(a => a.JobPostId == postId).Select(a => a.Id).SingleAsync();
        return (owner, id);
    }

    [Fact]
    public async Task Member_GetsTheApplicationAndTheCv()
    {
        var (owner, id) = await ApplicationAsync();

        var details = await owner.GetFromJsonAsync<GetApplicationByIdQueryDto>($"/Applications/{id}");
        var cv = await owner.GetAsync($"/Applications/{id}/cv");

        Assert.Equal("Amer", details!.FirstName);
        Assert.Equal("Senior .NET developer", details.JobTitle);
        Assert.Equal("Amer Jamakovic CV.pdf", details.CvFileName);
        Assert.Equal(HttpStatusCode.OK, cv.StatusCode);
        Assert.Equal("application/pdf", cv.Content.Headers.ContentType!.MediaType);
        Assert.Equal("Amer Jamakovic CV.pdf", cv.Content.Headers.ContentDisposition!.FileNameStar);
        Assert.Equal(PdfBytes, await cv.Content.ReadAsByteArrayAsync());
    }

    [Fact]
    public async Task AnotherCompanyOrAnonymous_DoesNotGetTheCv()
    {
        var (_, id) = await ApplicationAsync();
        var (otherOwner, _) = await ApplicationAsync();

        Assert.Equal(HttpStatusCode.NotFound, (await otherOwner.GetAsync($"/Applications/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await otherOwner.GetAsync($"/Applications/{id}/cv")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await _factory.CreateClient().GetAsync($"/Applications/{id}/cv")).StatusCode);
    }
}
