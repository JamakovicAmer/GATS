using Market.Application.Modules.Lookups.Queries.GetAll;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.LookupTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class LookupsIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public LookupsIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Get_Lookups_Anonymous_ReturnsOk()
    {
        // Arrange
        var client = _factory.CreateClient(); // no Bearer token: the public job search needs the filters

        // Act
        var response = await client.GetAsync("/Lookups");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Get_Lookups_ReturnsAllSeededLists()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var lookups = await client.GetFromJsonAsync<GetLookupsQueryDto>("/Lookups");

        // Assert
        Assert.NotNull(lookups);
        Assert.Contains(lookups.Cities, c => c.Name == "Mostar" && c.CountryCode == "BA");
        Assert.NotEmpty(lookups.Industries);
        Assert.NotEmpty(lookups.JobCategories);
        Assert.NotEmpty(lookups.EmploymentTypes);
        Assert.Equal(["On-site", "Hybrid", "Remote"], lookups.WorkModes.Select(w => w.Name));
    }

    [Fact]
    public async Task Get_Lookups_SeniorityLevels_AreOrderedBySeniorityNotByName()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var lookups = await client.GetFromJsonAsync<GetLookupsQueryDto>("/Lookups");

        // Assert
        Assert.NotNull(lookups);
        Assert.Equal(["Intern", "Junior", "Mid-level", "Senior", "Lead"], lookups.SeniorityLevels.Select(s => s.Name));
    }

    [Fact]
    public async Task Get_Lookups_Cities_AreOrderedByCountryThenName()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var lookups = await client.GetFromJsonAsync<GetLookupsQueryDto>("/Lookups");

        // Assert
        Assert.NotNull(lookups);
        // Country codes are plain ASCII, so ordinal order is correct for them.
        var countryCodes = lookups.Cities.Select(c => c.CountryCode).ToList();
        Assert.Equal(countryCodes.Order(StringComparer.Ordinal), countryCodes);

        // City names are compared by the database collation (e.g. "Š" next to "S"), so only a few known pairs are checked.
        var names = lookups.Cities.Select(c => c.Name).ToList();
        Assert.Equal("Banja Luka", names[0]);
        Assert.True(names.IndexOf("Mostar") < names.IndexOf("Sarajevo"));
    }
}
