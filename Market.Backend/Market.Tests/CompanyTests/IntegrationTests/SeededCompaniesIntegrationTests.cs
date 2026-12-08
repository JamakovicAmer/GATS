using Market.Application.Modules.Companies.Queries.GetCurrent;
using Market.Application.Modules.Companies.Queries.GetMy;
using Market.Domain.Entities.Companies;
using Market.Shared.Constants;
using System.Net;
using System.Net.Http.Json;
using static Market.Tests.CompanyTests.CompanyTestHelper;
using Factory = Market.Tests.CustomWebApplicationFactory<Program>;

namespace Market.Tests.CompanyTests.IntegrationTests;

/// <summary>
/// The demo data contains a user for every company role, and they work as the roles promise.
/// The tests only read the seeded data, so they do not change it for other tests.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class SeededCompaniesIntegrationTests
{
    private readonly Factory _factory;

    public SeededCompaniesIntegrationTests(Factory factory)
    {
        _factory = factory;
    }

    private async Task<string> LoginAsync(string email)
    {
        var response = await _factory.CreateClient()
            .PostAsJsonAsync("api/auth/login", new { Email = email, Password = Factory.CompanyUserPassword });
        response.EnsureSuccessStatusCode();
        var tokens = await response.Content.ReadFromJsonAsync<Market.Application.Modules.Auth.Commands.Login.LoginCommandDto>();
        return tokens!.AccessToken;
    }

    [Theory]
    [InlineData(Factory.NeretvaOwnerEmail, "Owner", Factory.NeretvaSlug)]
    [InlineData(Factory.NeretvaRecruiterEmail, "Recruiter", Factory.NeretvaSlug)]
    [InlineData(Factory.NeretvaViewerEmail, "Viewer", Factory.NeretvaSlug)]
    [InlineData(Factory.BosnaOwnerEmail, "Owner", Factory.BosnaSlug)]
    [InlineData(Factory.BosnaRecruiterEmail, "Recruiter", Factory.BosnaSlug)]
    public async Task SeededUser_LogsIntoItsCompanyWithItsRole(string email, string role, string slug)
    {
        var token = await LoginAsync(email);

        Assert.Equal(role, ReadClaim(token, AppClaimTypes.CompanyRole));
        var current = await _factory.WithToken(token).GetFromJsonAsync<GetCurrentCompanyQueryDto>("/Companies/current");
        Assert.Equal(slug, current!.Slug);
    }

    [Fact]
    public async Task UserInTwoCompanies_SeesBoth_WithDifferentRoles()
    {
        var token = await LoginAsync(Factory.NeretvaRecruiterEmail);

        var companies = await _factory.WithToken(token).GetFromJsonAsync<List<GetMyCompaniesQueryDto>>("/Companies/my");

        Assert.Equal(2, companies!.Count);
        Assert.Equal(CompanyRole.Recruiter, companies.Single(c => c.Slug == Factory.NeretvaSlug).Role);
        Assert.Equal(CompanyRole.Viewer, companies.Single(c => c.Slug == Factory.BosnaSlug).Role);
    }

    [Theory]
    [InlineData(Factory.NeretvaRecruiterEmail)]
    [InlineData(Factory.NeretvaViewerEmail)]
    public async Task SeededNonOwner_CannotChangeCompanyData(string email)
    {
        var token = await LoginAsync(email);

        var response = await _factory.WithToken(token).PutAsJsonAsync("/Companies/current", new
        {
            Name = "Promijenjeno",
            IndustryId,
            EmployeeCount = 1,
            CityId,
            Address = "Adresa 1",
            Email = "a@b.ba"
        });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
