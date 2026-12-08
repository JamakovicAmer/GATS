using Market.Application.Common;
using Market.Application.Modules.Auth.Queries.GetMe;
using Market.Application.Modules.Companies.Commands.Register;
using Market.Domain.Entities.Companies;
using Market.Shared.Dtos;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Market.Tests.CompanyTests.IntegrationTests;

/// <summary>
/// POST /Companies/register: the company, its owner account and the Owner membership are created together.
/// Every test uses a new owner email, so the tests do not depend on each other.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class CompanyRegistrationIntegrationTests
{
    // Seeded lookup Ids (StaticDataSeeder): industry 1 = "Information technology", city 10 = "Mostar"
    private const int IndustryId = 1;
    private const int CityId = 10;

    private readonly CustomWebApplicationFactory<Program> _factory;

    public CompanyRegistrationIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private static object ValidRequest(string companyName, string ownerEmail, int industryId = IndustryId, int cityId = CityId) => new
    {
        CompanyName = companyName,
        IndustryId = industryId,
        EmployeeCount = 25,
        CityId = cityId,
        CompanyAddress = "Kneza Domagoja 1",
        CompanyEmail = "info@firma.ba",
        CompanyPhone = "+387 36 123 456",
        Website = "https://firma.ba",
        Firstname = "Amer",
        Lastname = "Jamakovic",
        Email = ownerEmail,
        Password = "Lozinka123",
        Phone = ""
    };

    private static string NewEmail() => $"owner-{Guid.NewGuid():N}@test.local";

    [Fact]
    public async Task Post_Register_CreatesCompanyOwnerAndMembership_AndLogsOwnerIn()
    {
        // Arrange
        var client = _factory.CreateClient();
        var email = NewEmail();

        // Act
        var response = await client.PostAsJsonAsync("/Companies/register", ValidRequest("Čelik d.o.o.", email));

        // Assert: tokens work like after login
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<RegisterCompanyCommandDto>();
        Assert.NotNull(result);
        Assert.StartsWith("celik-d-o-o", result.CompanySlug);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
        var me = await client.GetFromJsonAsync<GetMeQueryDto>("api/auth/me");
        Assert.Equal(email, me!.Email);
        Assert.False(me.IsAdmin);

        // Assert: the owner is the first member of the new company
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        // No company request here, so the tenant filter would hide every membership
        var member = await db.CompanyMembers
            .IgnoreQueryFilters([QueryFilters.Tenant])
            .Include(m => m.Company)
            .SingleAsync(m => m.CompanyId == result.CompanyId);

        Assert.Equal(me.Id, member.UserId);
        Assert.Equal(CompanyRole.Owner, member.Role);
        Assert.Equal("0001", member.EmployeeCode);
        Assert.True(member.IsActive);
        Assert.True(member.Company!.IsActive);
        Assert.Equal("Čelik d.o.o.", member.Company.Name);
    }

    [Fact]
    public async Task Post_Register_SameCompanyName_GetsDifferentSlug()
    {
        // Arrange
        var client = _factory.CreateClient();
        var name = $"Firma {Guid.NewGuid():N}";

        // Act
        var first = await (await client.PostAsJsonAsync("/Companies/register", ValidRequest(name, NewEmail())))
            .Content.ReadFromJsonAsync<RegisterCompanyCommandDto>();
        var second = await (await client.PostAsJsonAsync("/Companies/register", ValidRequest(name, NewEmail())))
            .Content.ReadFromJsonAsync<RegisterCompanyCommandDto>();

        // Assert
        Assert.Equal(first!.CompanySlug + "-2", second!.CompanySlug);
    }

    [Fact]
    public async Task Post_Register_EmailAlreadyRegistered_ShouldReturnConflict_AndCreateNothing()
    {
        // Arrange: a seeded account
        var client = _factory.CreateClient();
        var name = $"Duplikat {Guid.NewGuid():N}";

        // Act
        var response = await client.PostAsJsonAsync("/Companies/register",
            ValidRequest(name, CustomWebApplicationFactory<Program>.AdminEmail));

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        Assert.False(await db.Companies.AnyAsync(c => c.Name == name));
    }

    [Theory]
    [InlineData(9999, CityId)]
    [InlineData(IndustryId, 9999)]
    public async Task Post_Register_UnknownIndustryOrCity_ShouldReturnNotFound(int industryId, int cityId)
    {
        // Act
        var response = await _factory.CreateClient().PostAsJsonAsync("/Companies/register",
            ValidRequest("Nepostojeci sifarnik", NewEmail(), industryId, cityId));

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Post_Register_InvalidFields_ShouldReturnFieldErrors()
    {
        // Arrange: no company name, bad website, weak password, bad phone
        var request = new
        {
            CompanyName = "",
            IndustryId = IndustryId,
            EmployeeCount = 0,
            CityId = CityId,
            CompanyAddress = "Adresa 1",
            CompanyEmail = "info@firma.ba",
            Website = "firma.ba",
            Firstname = "Armin",
            Lastname = "Sehic",
            Email = NewEmail(),
            Password = "kratka",
            Phone = "abc"
        };

        // Act
        var response = await _factory.CreateClient().PostAsJsonAsync("/Companies/register", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
        var fields = error!.Errors!.Select(e => e.Field).ToHashSet(StringComparer.OrdinalIgnoreCase);
        Assert.Superset(new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { "companyName", "employeeCount", "website", "password", "phone" }, fields);
    }
}
