using Market.Application.Common;
using Market.Application.Modules.Applications.Public.Commands.Submit;
using Market.Domain.Entities.Jobs;
using Market.Shared.Dtos;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using static Market.Tests.ApplicationTests.ApplicationTestHelper;
using static Market.Tests.JobTests.JobPostTestHelper;

namespace Market.Tests.ApplicationTests.IntegrationTests;

/// <summary>
/// Public application form (/public/jobs/{token}/apply): anonymous, CV as PDF, consent, duplicate check.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class SubmitApplicationIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public SubmitApplicationIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private async Task<T> QueryDbAsync<T>(Func<DatabaseContext, Task<T>> query)
    {
        using var scope = _factory.Services.CreateScope();
        return await query(scope.ServiceProvider.GetRequiredService<DatabaseContext>());
    }

    private static async Task<string[]> ErrorFieldsAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
        return error!.Errors!.Select(e => e.Field).ToArray();
    }

    [Fact]
    public async Task Apply_SavesApplicantAndApplicationInTheAppliedStage()
    {
        var (_, companyId, postId, token) = await PublishedPostAsync(_factory);

        var response = await ApplyAsync(_factory.CreateClient(), token, Form(email: "  Amer.Jamakovic@Example.com "));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<SubmitApplicationCommandDto>();
        Assert.Equal("Senior .NET developer", result!.JobTitle);

        var saved = await QueryDbAsync(db => db.Applications.IgnoreQueryFilters()
            .Where(a => a.JobPostId == postId)
            .Select(a => new
            {
                a.CompanyId,
                a.Applicant!.Email,
                ApplicantCompanyId = a.Applicant.CompanyId,
                StageType = a.CurrentStage!.StageType,
                a.CvFileName,
                a.CvFilePath,
                a.CvFileSizeBytes,
                a.DesiredSalaryMax
            })
            .SingleAsync());

        Assert.Equal(companyId, saved.CompanyId);
        Assert.Equal(companyId, saved.ApplicantCompanyId);
        Assert.Equal("amer.jamakovic@example.com", saved.Email);
        Assert.Equal(PipelineStageType.Applied, saved.StageType);
        Assert.Equal("Amer Jamakovic CV.pdf", saved.CvFileName);
        Assert.Equal(PdfBytes.Length, saved.CvFileSizeBytes);
        Assert.Equal(4000m, saved.DesiredSalaryMax);
        // the CV is not under wwwroot, so there is no public URL for it
        Assert.StartsWith("cvs/", saved.CvFilePath);
    }

    [Fact]
    public async Task SameEmailTwice_Returns409_ButAnotherPostOfTheCompanyReusesTheApplicant()
    {
        var (owner, companyId, _, token) = await PublishedPostAsync(_factory);
        var secondId = await CreateAsync(owner, PostRequest(title: "Junior Angular developer"));
        await owner.PostAsync($"/JobPosts/{secondId}/publish", null);
        var secondToken = await QueryDbAsync(db =>
            db.JobPosts.IgnoreQueryFilters().Where(p => p.Id == secondId).Select(p => p.PublicToken).SingleAsync());
        var anonymous = _factory.CreateClient();

        Assert.Equal(HttpStatusCode.Created, (await ApplyAsync(anonymous, token, Form())).StatusCode);
        var again = await ApplyAsync(anonymous, token, Form(email: "AMER.jamakovic@example.com"));
        var otherPost = await ApplyAsync(anonymous, secondToken, Form());

        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal(HttpStatusCode.Created, otherPost.StatusCode);
        var applicants = await QueryDbAsync(db => db.Applicants.IgnoreQueryFilters().CountAsync(a => a.CompanyId == companyId));
        Assert.Equal(1, applicants);
    }

    [Fact]
    public async Task InvalidFields_ReturnFieldErrors()
    {
        var (_, _, _, token) = await PublishedPostAsync(_factory);

        var response = await ApplyAsync(_factory.CreateClient(), token, Form(
            email: "not-an-email",
            overrides: new()
            {
                ["FirstName"] = " ",
                ["DesiredSalaryMin"] = "5000",
                ["DesiredSalaryMax"] = "4000",
                ["AvailableFrom"] = DateTime.UtcNow.Date.AddDays(-1).ToString("yyyy-MM-dd"),
                ["GdprConsent"] = "false"
            }));

        var fields = await ErrorFieldsAsync(response);
        Assert.Contains("firstName", fields);
        Assert.Contains("email", fields);
        Assert.Contains("desiredSalaryMax", fields);
        Assert.Contains("availableFrom", fields);
        Assert.Contains("gdprConsent", fields);
    }

    [Fact]
    public async Task CvMustBeARealPdf()
    {
        var (_, _, postId, token) = await PublishedPostAsync(_factory);
        var anonymous = _factory.CreateClient();

        var missing = await ApplyAsync(anonymous, token, Form(includeCv: false));
        var wrongExtension = await ApplyAsync(anonymous, token, Form(cvFileName: "cv.docx"));
        var fakePdf = await ApplyAsync(anonymous, token, Form(cv: "MZ this is not a pdf"u8.ToArray()));

        Assert.Contains("cv", await ErrorFieldsAsync(missing));
        Assert.Contains("cv", await ErrorFieldsAsync(wrongExtension));
        Assert.Contains("cv", await ErrorFieldsAsync(fakePdf));
        Assert.False(await QueryDbAsync(db => db.Applications.IgnoreQueryFilters().AnyAsync(a => a.JobPostId == postId)));
    }

    [Fact]
    public async Task ClosedPost_Returns404()
    {
        var (owner, _, postId, token) = await PublishedPostAsync(_factory);
        await owner.PostAsync($"/JobPosts/{postId}/close", null);

        var response = await ApplyAsync(_factory.CreateClient(), token, Form());

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Apply_SendsAConfirmationEmailToTheApplicant()
    {
        var (_, _, _, token) = await PublishedPostAsync(_factory);
        var email = $"amer.{Guid.NewGuid():N}@example.com";

        var response = await ApplyAsync(_factory.CreateClient(), token, Form(email: email));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var sent = Assert.Single(_factory.Emails.SentTo(email));
        Assert.Equal("Prijava na oglas Senior .NET developer", sent.Subject);
        Assert.Contains("Poštovani/poštovana Amer,", sent.HtmlBody);
        Assert.Contains("Vaša prijava na oglas Senior .NET developer je zaprimljena.", sent.HtmlBody);
    }
}
