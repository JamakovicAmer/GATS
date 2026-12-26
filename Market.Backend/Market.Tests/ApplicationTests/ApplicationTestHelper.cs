using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Market.Application.Modules.Jobs.JobPosts.Queries.GetById;
using Market.Domain.Entities.Companies;
using Market.Tests.JobTests;
using Microsoft.Extensions.DependencyInjection;
using static Market.Tests.CompanyTests.CompanyTestHelper;

namespace Market.Tests.ApplicationTests;

/// <summary>
/// Multipart bodies for the public application form and a published post to apply to.
/// </summary>
public static class ApplicationTestHelper
{
    /// <summary>Smallest content the server accepts as a PDF (it checks the "%PDF-" signature).</summary>
    public static byte[] PdfBytes { get; } = Encoding.ASCII.GetBytes("%PDF-1.4\n1 0 obj << >> endobj\ntrailer << >>\n%%EOF\n");

    /// <summary>A new company with a license and one published post; returns its owner, company and public token.</summary>
    public static async Task<(HttpClient Owner, int CompanyId, int PostId, Guid Token)> PublishedPostAsync(
        CustomWebApplicationFactory<Program> factory)
    {
        var (owner, companyId) = await JobPostTestHelper.NewPublishingOwnerAsync(factory);
        var postId = await JobPostTestHelper.CreateAsync(owner, JobPostTestHelper.PostRequest());
        Assert.Equal(HttpStatusCode.NoContent, (await owner.PostAsync($"/JobPosts/{postId}/publish", null)).StatusCode);
        var post = await owner.GetFromJsonAsync<GetJobPostByIdQueryDto>($"/JobPosts/{postId}");
        return (owner, companyId, postId, post!.PublicToken);
    }

    /// <summary>
    /// A valid application. Any field can be changed through <paramref name="overrides"/> (null value = leave the field out).
    /// </summary>
    public static MultipartFormDataContent Form(
        string email = "amer.jamakovic@example.com",
        Dictionary<string, string?>? overrides = null,
        byte[]? cv = null,
        string cvFileName = "Amer Jamakovic CV.pdf",
        bool includeCv = true)
    {
        var fields = new Dictionary<string, string?>
        {
            ["FirstName"] = "Amer",
            ["LastName"] = "Jamakovic",
            ["Email"] = email,
            ["Phone"] = "+387 61 123 456",
            ["CityId"] = "1",
            ["LinkedInUrl"] = "https://www.linkedin.com/in/amer-jamakovic",
            ["CoverLetter"] = "Imam tri godine iskustva s .NET-om i Angularom.",
            ["DesiredSalaryMin"] = "3000",
            ["DesiredSalaryMax"] = "4000",
            ["DesiredSalaryCurrencyId"] = JobPostTestHelper.Bam.ToString(),
            ["AvailableFrom"] = DateTime.UtcNow.Date.AddDays(14).ToString("yyyy-MM-dd"),
            ["GdprConsent"] = "true"
        };

        foreach (var (key, value) in overrides ?? [])
            fields[key] = value;

        var form = new MultipartFormDataContent();
        foreach (var (key, value) in fields)
        {
            if (value is not null)
                form.Add(new StringContent(value), key);
        }

        if (includeCv)
        {
            var file = new ByteArrayContent(cv ?? PdfBytes);
            file.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
            form.Add(file, "Cv", cvFileName);
        }

        return form;
    }

    /// <summary>A published post with one valid application; returns the owner, the company and the application id.</summary>
    public static async Task<(HttpClient Owner, int CompanyId, int ApplicationId)> ApplicationAsync(
        CustomWebApplicationFactory<Program> factory,
        Dictionary<string, string?>? overrides = null)
    {
        var (owner, companyId, postId, token) = await PublishedPostAsync(factory);
        Assert.Equal(HttpStatusCode.Created, (await ApplyAsync(factory.CreateClient(), token, Form(overrides: overrides))).StatusCode);

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        var id = await db.Applications.IgnoreQueryFilters().Where(a => a.JobPostId == postId).Select(a => a.Id).SingleAsync();
        return (owner, companyId, id);
    }

    /// <summary>A new user who is a member of the company with the given role (logged in).</summary>
    public static async Task<HttpClient> MemberAsync(CustomWebApplicationFactory<Program> factory, int companyId, CompanyRole role)
    {
        var client = factory.CreateClient();
        var (userId, email) = await RegisterUserAsync(client);
        await AddMemberAsync(factory.Services, companyId, userId, role);
        return factory.WithToken((await LoginAsync(client, email)).AccessToken);
    }

    public static Task<HttpResponseMessage> ApplyAsync(HttpClient client, Guid token, MultipartFormDataContent form) =>
        client.PostAsync($"/public/jobs/{token}/apply", form);
}
