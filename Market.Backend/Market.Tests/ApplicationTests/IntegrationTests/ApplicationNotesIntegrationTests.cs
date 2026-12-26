using Market.Application.Modules.Applications.Notes.Queries.List;
using Market.Domain.Entities.Companies;
using Market.Shared.Dtos;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using static Market.Tests.ApplicationTests.ApplicationTestHelper;
using static Market.Tests.CompanyTests.CompanyTestHelper;

namespace Market.Tests.ApplicationTests.IntegrationTests;

/// <summary>
/// Internal notes on an application: Owner and Recruiter write, every member reads,
/// the author or the Owner deletes, other companies see nothing.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class ApplicationNotesIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public ApplicationNotesIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private async Task<(HttpClient Owner, int CompanyId, int ApplicationId)> ApplicationAsync()
    {
        var (owner, companyId, postId, token) = await PublishedPostAsync(_factory);
        Assert.Equal(HttpStatusCode.Created, (await ApplyAsync(_factory.CreateClient(), token, Form())).StatusCode);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        var id = await db.Applications.IgnoreQueryFilters().Where(a => a.JobPostId == postId).Select(a => a.Id).SingleAsync();
        return (owner, companyId, id);
    }

    private async Task<HttpClient> MemberAsync(int companyId, CompanyRole role)
    {
        var client = _factory.CreateClient();
        var (userId, email) = await RegisterUserAsync(client);
        await AddMemberAsync(_factory.Services, companyId, userId, role);
        return _factory.WithToken((await LoginAsync(client, email)).AccessToken);
    }

    private static async Task<int> AddNoteAsync(HttpClient client, int applicationId, string text)
    {
        var response = await client.PostAsJsonAsync($"/Applications/{applicationId}/notes", new { Text = text });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return await response.Content.ReadFromJsonAsync<int>();
    }

    private static async Task<List<ListApplicationNotesQueryDto>> NotesAsync(HttpClient client, int applicationId) =>
        (await client.GetFromJsonAsync<List<ListApplicationNotesQueryDto>>($"/Applications/{applicationId}/notes"))!;

    [Fact]
    public async Task RecruiterAddsNotes_ViewerReadsThem_NewestFirst()
    {
        var (_, companyId, id) = await ApplicationAsync();
        var recruiter = await MemberAsync(companyId, CompanyRole.Recruiter);
        var viewer = await MemberAsync(companyId, CompanyRole.Viewer);

        await AddNoteAsync(recruiter, id, "  Dobar CV, pozvati na intervju.  ");
        await AddNoteAsync(recruiter, id, "Intervju dogovoren za ponedjeljak.");

        var notes = await NotesAsync(viewer, id);
        Assert.Equal(["Intervju dogovoren za ponedjeljak.", "Dobar CV, pozvati na intervju."], notes.Select(n => n.Text));
        Assert.All(notes, n => Assert.False(n.CanDelete));
        Assert.Equal(HttpStatusCode.Forbidden,
            (await viewer.PostAsJsonAsync($"/Applications/{id}/notes", new { Text = "Posmatrač piše" })).StatusCode);
    }

    [Fact]
    public async Task EmptyOrTooLongNote_ReturnsFieldError()
    {
        var (owner, _, id) = await ApplicationAsync();

        var empty = await owner.PostAsJsonAsync($"/Applications/{id}/notes", new { Text = "   " });
        var tooLong = await owner.PostAsJsonAsync($"/Applications/{id}/notes", new { Text = new string('a', 2001) });

        Assert.Equal(HttpStatusCode.BadRequest, empty.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, tooLong.StatusCode);
        Assert.Contains((await empty.Content.ReadFromJsonAsync<ErrorDto>())!.Errors!, e => e.Field == "text");
    }

    [Fact]
    public async Task OnlyTheAuthorOrTheOwnerDeletesANote()
    {
        var (owner, companyId, id) = await ApplicationAsync();
        var author = await MemberAsync(companyId, CompanyRole.Recruiter);
        var otherRecruiter = await MemberAsync(companyId, CompanyRole.Recruiter);
        var first = await AddNoteAsync(author, id, "Prva bilješka");
        var second = await AddNoteAsync(author, id, "Druga bilješka");

        Assert.Equal(HttpStatusCode.Forbidden, (await otherRecruiter.DeleteAsync($"/Applications/notes/{first}")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await author.DeleteAsync($"/Applications/notes/{first}")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await owner.DeleteAsync($"/Applications/notes/{second}")).StatusCode);
        Assert.Empty(await NotesAsync(owner, id));
    }

    [Fact]
    public async Task AnotherCompany_SeesNoNotes()
    {
        var (owner, _, id) = await ApplicationAsync();
        var (otherOwner, _, _) = await ApplicationAsync();
        var noteId = await AddNoteAsync(owner, id, "Interna bilješka");

        Assert.Equal(HttpStatusCode.NotFound, (await otherOwner.GetAsync($"/Applications/{id}/notes")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await otherOwner.PostAsJsonAsync($"/Applications/{id}/notes", new { Text = "Tuđa bilješka" })).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await otherOwner.DeleteAsync($"/Applications/notes/{noteId}")).StatusCode);
    }
}
