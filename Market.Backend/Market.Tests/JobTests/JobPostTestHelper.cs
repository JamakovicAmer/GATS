using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.JobTests;

/// <summary>
/// Request bodies and helpers for job post tests. Lookup Ids are seeded values (HasData, Ids start at 1).
/// </summary>
public static class JobPostTestHelper
{
    public const int Bam = 1;
    public const int Eur = 2;

    public static object PostRequest(
        string title = "Senior .NET developer",
        int cityId = 1,
        decimal? salaryMin = 3000m,
        decimal? salaryMax = 4500m,
        int openPositions = 2,
        DateTime? deadline = null,
        int currencyId = Bam) => new
    {
        Title = title,
        Description = "Rad na web aplikacijama u .NET-u i Angularu.",
        CityId = cityId,
        JobCategoryId = 1,
        EmploymentTypeId = 1,
        SeniorityLevelId = 1,
        WorkModeId = 1,
        SalaryMin = salaryMin,
        SalaryMax = salaryMax,
        SalaryCurrencyId = currencyId,
        IsSalaryGross = false,
        IsSalaryPublic = true,
        OpenPositions = openPositions,
        ApplicationDeadline = deadline ?? DateTime.UtcNow.Date.AddDays(30)
    };

    /// <summary>Creates a post and returns its Id (expects 201).</summary>
    public static async Task<int> CreateAsync(HttpClient client, object request)
    {
        var response = await client.PostAsJsonAsync("/JobPosts", request);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<Dictionary<string, int>>();
        return body!["id"];
    }
}
