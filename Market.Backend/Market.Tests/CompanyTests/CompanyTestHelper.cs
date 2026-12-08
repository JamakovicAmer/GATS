using Market.Application.Modules.Auth.Commands.Login;
using Market.Application.Modules.Companies.Commands.Register;
using Market.Domain.Entities.Companies;
using Microsoft.Extensions.DependencyInjection;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Market.Tests.CompanyTests;

/// <summary>
/// Creates companies, users and memberships for company tests. Every call uses new emails,
/// so the tests do not depend on each other or on their order.
/// </summary>
internal static class CompanyTestHelper
{
    public const string Password = "Lozinka123";

    // Seeded lookup Ids (StaticDataSeeder): industry 1 = "Information technology", city 10 = "Mostar"
    public const int IndustryId = 1;
    public const int CityId = 10;

    public static string NewEmail(string prefix = "user") => $"{prefix}-{Guid.NewGuid():N}@test.local";

    /// <summary>Registers a company with a new owner; returns the owner's tokens and the company.</summary>
    public static async Task<(RegisterCompanyCommandDto Company, string OwnerEmail)> RegisterCompanyAsync(
        HttpClient client, string companyName = "Buza i Sehic d.o.o.")
    {
        var ownerEmail = NewEmail("owner");
        var response = await client.PostAsJsonAsync("/Companies/register", new
        {
            CompanyName = companyName,
            IndustryId,
            EmployeeCount = 25,
            CityId,
            CompanyAddress = "Kneza Domagoja 1",
            CompanyEmail = "info@firma.ba",
            Firstname = "Amer",
            Lastname = "Jamakovic",
            Email = ownerEmail,
            Password
        });
        response.EnsureSuccessStatusCode();

        var company = await response.Content.ReadFromJsonAsync<RegisterCompanyCommandDto>()
            ?? throw new InvalidOperationException("Empty registration response.");
        return (company, ownerEmail);
    }

    /// <summary>Registers a user without a company (customer registration); returns the Id and email.</summary>
    public static async Task<(int UserId, string Email)> RegisterUserAsync(HttpClient client)
    {
        var email = NewEmail();
        var response = await client.PostAsJsonAsync("api/auth/register", new
        {
            Firstname = "Armin",
            Lastname = "Ihtijarevic",
            Email = email,
            Password
        });
        response.EnsureSuccessStatusCode();

        var tokens = await response.Content.ReadFromJsonAsync<LoginCommandDto>()
            ?? throw new InvalidOperationException("Empty registration response.");
        return (int.Parse(ReadClaim(tokens.AccessToken, "sub")!), email);
    }

    /// <summary>Adds a membership directly in the database (team invitations come in a later issue).</summary>
    public static async Task AddMemberAsync(
        IServiceProvider services, int companyId, int userId, CompanyRole role, bool isActive = true)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

        var count = await db.CompanyMembers.IgnoreQueryFilters().CountAsync(m => m.CompanyId == companyId);
        db.CompanyMembers.Add(new CompanyMemberEntity
        {
            CompanyId = companyId,
            UserId = userId,
            Role = role,
            EmployeeCode = (count + 1).ToString("0000"),
            JoinedAtUtc = DateTime.UtcNow,
            IsActive = isActive
        });
        await db.SaveChangesAsync();
    }

    public static async Task<LoginCommandDto> LoginAsync(HttpClient client, string email)
    {
        var response = await client.PostAsJsonAsync("api/auth/login", new { Email = email, Password });
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<LoginCommandDto>()
            ?? throw new InvalidOperationException("Empty login response.");
    }

    /// <summary>New client that sends the given access token.</summary>
    public static HttpClient WithToken(this CustomWebApplicationFactory<Program> factory, string accessToken)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        return client;
    }

    /// <summary>Value of a claim in the access token (without validating it).</summary>
    public static string? ReadClaim(string accessToken, string claimType) =>
        new JwtSecurityTokenHandler().ReadJwtToken(accessToken).Claims.FirstOrDefault(c => c.Type == claimType)?.Value;
}
