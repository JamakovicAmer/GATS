using Market.Application.Modules.Applications.Common;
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
    private async Task<(HttpClient Owner, int ApplicationId)> ApplicationAsync(Dictionary<string, string?>? overrides = null)
    {
        var (owner, _, postId, token) = await PublishedPostAsync(_factory);
        Assert.Equal(HttpStatusCode.Created, (await ApplyAsync(_factory.CreateClient(), token, Form(overrides: overrides))).StatusCode);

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

    [Fact]
    public async Task DesiredSalary_IsConvertedToThePostCurrencyAndCompared()
    {
        // the post pays 3.000 to 4.500 KM (JobPostTestHelper.PostRequest); 1 EUR = 1,95583 KM
        var (sameCurrency, sameId) = await ApplicationAsync();
        var (inRange, inRangeId) = await ApplicationAsync(Eur(2000, 2500));
        var (above, aboveId) = await ApplicationAsync(Eur(3000, 3500));

        var same = await sameCurrency.GetFromJsonAsync<GetApplicationByIdQueryDto>($"/Applications/{sameId}");
        var overlap = await inRange.GetFromJsonAsync<GetApplicationByIdQueryDto>($"/Applications/{inRangeId}");
        var tooHigh = await above.GetFromJsonAsync<GetApplicationByIdQueryDto>($"/Applications/{aboveId}");

        Assert.Equal(SalaryFit.InRange, same!.SalaryFit);
        Assert.Equal(3000m, same.DesiredSalaryMinInJobCurrency);
        Assert.Equal("BAM", same.JobSalaryCurrencyCode);

        Assert.Equal(SalaryFit.InRange, overlap!.SalaryFit);
        Assert.Equal(3911.66m, overlap.DesiredSalaryMinInJobCurrency);
        Assert.Equal(4889.58m, overlap.DesiredSalaryMaxInJobCurrency);

        Assert.Equal(SalaryFit.Above, tooHigh!.SalaryFit);
    }

    private static Dictionary<string, string?> Eur(decimal min, decimal max) => new()
    {
        ["DesiredSalaryMin"] = min.ToString(System.Globalization.CultureInfo.InvariantCulture),
        ["DesiredSalaryMax"] = max.ToString(System.Globalization.CultureInfo.InvariantCulture),
        ["DesiredSalaryCurrencyId"] = Market.Tests.JobTests.JobPostTestHelper.Eur.ToString()
    };
}
