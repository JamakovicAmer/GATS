using Market.Application.Common;
using Market.Application.Modules.Jobs.JobPosts.Queries.GetById;
using Market.Application.Modules.Jobs.JobPosts.Queries.List;
using Market.Domain.Entities.Companies;
using Market.Domain.Entities.Jobs;
using Market.Shared.Dtos;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using static Market.Tests.CompanyTests.CompanyTestHelper;
using static Market.Tests.JobTests.JobPostTestHelper;

namespace Market.Tests.JobTests.IntegrationTests;

/// <summary>
/// Job posts of a company (/JobPosts): CRUD of drafts, filters, roles and isolation between companies.
/// Every test registers its own company, so the posts of one test are never visible to another.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class JobPostsIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public JobPostsIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private async Task<(HttpClient Owner, int CompanyId)> NewOwnerAsync()
    {
        var (company, _) = await RegisterCompanyAsync(_factory.CreateClient());
        return (_factory.WithToken(company.AccessToken), company.CompanyId);
    }

    /// <summary>A new user with the given role in the company; returns its client.</summary>
    private async Task<HttpClient> NewMemberAsync(int companyId, CompanyRole role)
    {
        var client = _factory.CreateClient();
        var (userId, email) = await RegisterUserAsync(client);
        await AddMemberAsync(_factory.Services, companyId, userId, role);
        return _factory.WithToken((await LoginAsync(client, email)).AccessToken);
    }

    private async Task SetStatusAsync(int postId, JobPostStatus status)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        var post = await db.JobPosts.IgnoreQueryFilters().SingleAsync(p => p.Id == postId);
        post.Status = status;
        await db.SaveChangesAsync();
    }

    [Fact]
    public async Task Create_ThenGetById_ReturnsDraftWithLookupNames()
    {
        var (owner, _) = await NewOwnerAsync();
        var deadline = DateTime.UtcNow.Date.AddDays(20);

        var id = await CreateAsync(owner, PostRequest(deadline: deadline));
        var post = await owner.GetFromJsonAsync<GetJobPostByIdQueryDto>($"/JobPosts/{id}");

        Assert.Equal("Senior .NET developer", post!.Title);
        Assert.Equal(JobPostStatus.Draft, post.Status);
        Assert.Equal("BAM", post.SalaryCurrencyCode);
        Assert.False(string.IsNullOrEmpty(post.CityName));
        Assert.Equal("Amer Jamakovic", post.CreatedBy);
        // applications are open until the end of the chosen day
        Assert.Equal(deadline.AddDays(1).AddTicks(-1), post.ApplicationDeadlineUtc);
    }

    [Fact]
    public async Task List_FiltersBySearchStatusAndCity_NewestFirst()
    {
        var (owner, _) = await NewOwnerAsync();
        var first = await CreateAsync(owner, PostRequest("Junior tester", cityId: 1));
        var second = await CreateAsync(owner, PostRequest("Senior tester", cityId: 2));
        var third = await CreateAsync(owner, PostRequest("Disponent", cityId: 2));
        await SetStatusAsync(third, JobPostStatus.Published);

        var all = await owner.GetFromJsonAsync<PageResult<ListJobPostsQueryDto>>("/JobPosts");
        var testers = await owner.GetFromJsonAsync<PageResult<ListJobPostsQueryDto>>("/JobPosts?search=TESTER");
        var drafts = await owner.GetFromJsonAsync<PageResult<ListJobPostsQueryDto>>($"/JobPosts?status={(int)JobPostStatus.Draft}");
        var city2 = await owner.GetFromJsonAsync<PageResult<ListJobPostsQueryDto>>("/JobPosts?cityId=2");

        Assert.Equal([third, second, first], all!.Items.Select(p => p.Id));
        Assert.Equal([second, first], testers!.Items.Select(p => p.Id));
        Assert.Equal([second, first], drafts!.Items.Select(p => p.Id));
        Assert.Equal([third, second], city2!.Items.Select(p => p.Id));
    }

    [Fact]
    public async Task List_Paging()
    {
        var (owner, _) = await NewOwnerAsync();
        for (var i = 0; i < 3; i++)
            await CreateAsync(owner, PostRequest($"Oglas {i}"));

        var page = await owner.GetFromJsonAsync<PageResult<ListJobPostsQueryDto>>("/JobPosts?paging.page=2&paging.pageSize=2");

        Assert.Equal(3, page!.TotalItems);
        Assert.Single(page.Items);
    }

    [Fact]
    public async Task Create_WithUnknownCity_Returns404()
    {
        var (owner, _) = await NewOwnerAsync();

        var response = await owner.PostAsJsonAsync("/JobPosts", PostRequest(cityId: 9999));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_WithInvalidFields_ReturnsFieldErrors()
    {
        var (owner, _) = await NewOwnerAsync();

        var response = await owner.PostAsJsonAsync("/JobPosts", PostRequest(
            title: "", salaryMin: 5000m, salaryMax: 3000m, openPositions: 0, deadline: DateTime.UtcNow.Date.AddDays(-1)));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
        var fields = error!.Errors!.Select(e => e.Field).ToList();
        Assert.Contains("title", fields);
        Assert.Contains("salaryMax", fields);
        Assert.Contains("openPositions", fields);
        Assert.Contains("applicationDeadline", fields);
    }

    [Fact]
    public async Task Update_ChangesThePost_ButNotAClosedOne()
    {
        var (owner, _) = await NewOwnerAsync();
        var id = await CreateAsync(owner, PostRequest());

        var update = await owner.PutAsJsonAsync($"/JobPosts/{id}", PostRequest("Lead .NET developer", currencyId: Eur));
        Assert.Equal(HttpStatusCode.NoContent, update.StatusCode);
        var post = await owner.GetFromJsonAsync<GetJobPostByIdQueryDto>($"/JobPosts/{id}");
        Assert.Equal("Lead .NET developer", post!.Title);
        Assert.Equal("EUR", post.SalaryCurrencyCode);

        await SetStatusAsync(id, JobPostStatus.Closed);
        var closed = await owner.PutAsJsonAsync($"/JobPosts/{id}", PostRequest());
        Assert.Equal(HttpStatusCode.Conflict, closed.StatusCode);
    }

    [Fact]
    public async Task Delete_Draft_ButNotAPublishedPost()
    {
        var (owner, _) = await NewOwnerAsync();
        var draft = await CreateAsync(owner, PostRequest());
        var published = await CreateAsync(owner, PostRequest());
        await SetStatusAsync(published, JobPostStatus.Published);

        Assert.Equal(HttpStatusCode.NoContent, (await owner.DeleteAsync($"/JobPosts/{draft}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await owner.GetAsync($"/JobPosts/{draft}")).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await owner.DeleteAsync($"/JobPosts/{published}")).StatusCode);
    }

    [Fact]
    public async Task Recruiter_CanCreate_ViewerCanOnlyRead()
    {
        var (owner, companyId) = await NewOwnerAsync();
        var id = await CreateAsync(owner, PostRequest());
        var recruiter = await NewMemberAsync(companyId, CompanyRole.Recruiter);
        var viewer = await NewMemberAsync(companyId, CompanyRole.Viewer);

        await CreateAsync(recruiter, PostRequest("Junior tester"));

        Assert.Equal(HttpStatusCode.OK, (await viewer.GetAsync($"/JobPosts/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await viewer.PostAsJsonAsync("/JobPosts", PostRequest())).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await viewer.PutAsJsonAsync($"/JobPosts/{id}", PostRequest())).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await viewer.DeleteAsync($"/JobPosts/{id}")).StatusCode);
    }

    [Fact]
    public async Task PostOfAnotherCompany_IsNotFoundAndNotListed()
    {
        var (owner, _) = await NewOwnerAsync();
        var (otherOwner, _) = await NewOwnerAsync();
        var id = await CreateAsync(owner, PostRequest());

        Assert.Equal(HttpStatusCode.NotFound, (await otherOwner.GetAsync($"/JobPosts/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await otherOwner.PutAsJsonAsync($"/JobPosts/{id}", PostRequest())).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await otherOwner.DeleteAsync($"/JobPosts/{id}")).StatusCode);
        var list = await otherOwner.GetFromJsonAsync<PageResult<ListJobPostsQueryDto>>("/JobPosts");
        Assert.DoesNotContain(list!.Items, p => p.Id == id);
    }

    [Fact]
    public async Task UserWithoutCompany_Gets403()
    {
        var client = _factory.CreateClient();
        var (_, email) = await RegisterUserAsync(client);
        var user = _factory.WithToken((await LoginAsync(client, email)).AccessToken);

        Assert.Equal(HttpStatusCode.Forbidden, (await user.GetAsync("/JobPosts")).StatusCode);
    }
}
