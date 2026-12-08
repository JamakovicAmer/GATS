using Market.Application.Common;
using Market.Application.Modules.Auth.Commands.Login;
using Market.Application.Modules.Companies.Queries.GetCurrent;
using Market.Application.Modules.Companies.Queries.GetMy;
using Market.Domain.Entities.Companies;
using Market.Shared.Constants;
using Market.Shared.Dtos;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using static Market.Tests.CompanyTests.CompanyTestHelper;

namespace Market.Tests.CompanyTests.IntegrationTests;

/// <summary>
/// Active company in the access token, company role policies (checked in the database) and company switching.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class CompanyRolesIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public CompanyRolesIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private static object UpdateRequest(string name = "Jamakovic Soft", int? foundedYear = 2015) => new
    {
        Name = name,
        IndustryId,
        EmployeeCount = 40,
        FoundedYear = foundedYear,
        CityId,
        Address = "Bulevar 5",
        Email = "kontakt@jamakovic.ba",
        Phone = "+387 36 555 444",
        Website = "https://jamakovic.ba",
        Description = "Razvoj softvera.",
        Mission = "Kvalitetan softver.",
        Vision = "Najbolji tim u regiji."
    };

    [Fact]
    public async Task Register_TokenContainsActiveCompanyAndOwnerRole()
    {
        var (company, _) = await RegisterCompanyAsync(_factory.CreateClient());

        Assert.Equal(company.CompanyId.ToString(), ReadClaim(company.AccessToken, AppClaimTypes.CompanyId));
        Assert.Equal("Owner", ReadClaim(company.AccessToken, AppClaimTypes.CompanyRole));
    }

    [Fact]
    public async Task Get_Current_AsOwner_ReturnsCompanyAndRole()
    {
        var (company, _) = await RegisterCompanyAsync(_factory.CreateClient());
        var client = _factory.WithToken(company.AccessToken);

        var current = await client.GetFromJsonAsync<GetCurrentCompanyQueryDto>("/Companies/current");

        Assert.Equal(company.CompanyId, current!.Id);
        Assert.Equal(CompanyRole.Owner, current.MyRole);
        Assert.Equal("Mostar", current.CityName);
    }

    [Fact]
    public async Task UserWithoutCompany_GetCurrent_Returns403_AndHasNoCompanies()
    {
        var client = _factory.CreateClient();
        var (_, email) = await RegisterUserAsync(client);
        var tokens = await LoginAsync(client, email);
        var authed = _factory.WithToken(tokens.AccessToken);

        Assert.Null(ReadClaim(tokens.AccessToken, AppClaimTypes.CompanyId));
        Assert.Equal(HttpStatusCode.Forbidden, (await authed.GetAsync("/Companies/current")).StatusCode);
        Assert.Empty((await authed.GetFromJsonAsync<List<GetMyCompaniesQueryDto>>("/Companies/my"))!);
    }

    [Fact]
    public async Task Viewer_CanReadButCannotUpdateCompany()
    {
        var client = _factory.CreateClient();
        var (company, _) = await RegisterCompanyAsync(client);
        var (userId, email) = await RegisterUserAsync(client);
        await AddMemberAsync(_factory.Services, company.CompanyId, userId, CompanyRole.Viewer);

        var viewer = _factory.WithToken((await LoginAsync(client, email)).AccessToken);

        var current = await viewer.GetFromJsonAsync<GetCurrentCompanyQueryDto>("/Companies/current");
        Assert.Equal(CompanyRole.Viewer, current!.MyRole);

        var update = await viewer.PutAsJsonAsync("/Companies/current", UpdateRequest());
        Assert.Equal(HttpStatusCode.Forbidden, update.StatusCode);
    }

    [Fact]
    public async Task Owner_UpdatesCompany_SlugStaysTheSame()
    {
        var (company, _) = await RegisterCompanyAsync(_factory.CreateClient());
        var owner = _factory.WithToken(company.AccessToken);

        var response = await owner.PutAsJsonAsync("/Companies/current", UpdateRequest("Jamakovic Soft"));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var current = await owner.GetFromJsonAsync<GetCurrentCompanyQueryDto>("/Companies/current");
        Assert.Equal("Jamakovic Soft", current!.Name);
        Assert.Equal(2015, current.FoundedYear);
        Assert.Equal("Kvalitetan softver.", current.Mission);
        Assert.Equal(company.CompanySlug, current.Slug);
    }

    [Fact]
    public async Task Owner_UpdateWithFoundedYearInFuture_ReturnsFieldError()
    {
        var (company, _) = await RegisterCompanyAsync(_factory.CreateClient());
        var owner = _factory.WithToken(company.AccessToken);

        var response = await owner.PutAsJsonAsync("/Companies/current", UpdateRequest(foundedYear: DateTime.UtcNow.Year + 1));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
        Assert.Contains(error!.Errors!, e => e.Field == "foundedYear");
    }

    [Fact]
    public async Task DeactivatedMember_IsRejectedEvenWithValidToken()
    {
        var client = _factory.CreateClient();
        var (company, _) = await RegisterCompanyAsync(client);
        var (userId, email) = await RegisterUserAsync(client);
        await AddMemberAsync(_factory.Services, company.CompanyId, userId, CompanyRole.Recruiter);
        var recruiter = _factory.WithToken((await LoginAsync(client, email)).AccessToken);
        Assert.Equal(HttpStatusCode.OK, (await recruiter.GetAsync("/Companies/current")).StatusCode);

        // Deactivated while the access token is still valid
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
            var member = await db.CompanyMembers.IgnoreQueryFilters([QueryFilters.Tenant]).SingleAsync(m => m.CompanyId == company.CompanyId && m.UserId == userId);
            member.IsActive = false;
            await db.SaveChangesAsync();
        }

        Assert.Equal(HttpStatusCode.Forbidden, (await recruiter.GetAsync("/Companies/current")).StatusCode);
    }

    [Fact]
    public async Task Switch_ChangesActiveCompany_RevokesOldRefreshToken_AndIsRemembered()
    {
        var client = _factory.CreateClient();
        var (first, _) = await RegisterCompanyAsync(client, "Prva firma");
        var (second, _) = await RegisterCompanyAsync(client, "Druga firma");
        var (userId, email) = await RegisterUserAsync(client);
        await AddMemberAsync(_factory.Services, first.CompanyId, userId, CompanyRole.Recruiter);
        await AddMemberAsync(_factory.Services, second.CompanyId, userId, CompanyRole.Viewer);

        // Login: the company joined first
        var tokens = await LoginAsync(client, email);
        Assert.Equal(first.CompanyId.ToString(), ReadClaim(tokens.AccessToken, AppClaimTypes.CompanyId));

        var authed = _factory.WithToken(tokens.AccessToken);
        var companies = await authed.GetFromJsonAsync<List<GetMyCompaniesQueryDto>>("/Companies/my");
        Assert.Equal(2, companies!.Count);
        Assert.True(companies.Single(c => c.CompanyId == first.CompanyId).IsActive);

        // Switch
        var response = await authed.PostAsJsonAsync("/Companies/switch",
            new { CompanyId = second.CompanyId, RefreshToken = tokens.RefreshToken });
        response.EnsureSuccessStatusCode();
        var switched = await response.Content.ReadFromJsonAsync<LoginCommandDto>();
        Assert.Equal(second.CompanyId.ToString(), ReadClaim(switched!.AccessToken, AppClaimTypes.CompanyId));
        Assert.Equal("Viewer", ReadClaim(switched.AccessToken, AppClaimTypes.CompanyRole));

        // The old refresh token no longer works
        var refreshOld = await client.PostAsJsonAsync("api/auth/refresh", new { RefreshToken = tokens.RefreshToken });
        Assert.Equal(HttpStatusCode.Unauthorized, refreshOld.StatusCode);

        // The next login remembers the switched company
        var again = await LoginAsync(client, email);
        Assert.Equal(second.CompanyId.ToString(), ReadClaim(again.AccessToken, AppClaimTypes.CompanyId));
    }

    [Fact]
    public async Task Switch_ToCompanyOfWhichUserIsNotMember_Returns404()
    {
        var client = _factory.CreateClient();
        var (mine, _) = await RegisterCompanyAsync(client, "Moja firma");
        var (other, _) = await RegisterCompanyAsync(client, "Tudja firma");
        var owner = _factory.WithToken(mine.AccessToken);

        var response = await owner.PostAsJsonAsync("/Companies/switch",
            new { CompanyId = other.CompanyId, RefreshToken = mine.RefreshToken });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
