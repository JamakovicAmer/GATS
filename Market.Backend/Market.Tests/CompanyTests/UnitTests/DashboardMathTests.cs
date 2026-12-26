using Market.Application.Modules.Companies.Dashboard.Queries.Get;

namespace Market.Tests.CompanyTests.UnitTests;

/// <summary>Average time to hire on the company dashboard.</summary>
public class DashboardMathTests
{
    private static readonly DateTime Start = new(2026, 12, 1, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void NoHires_GivesNull()
    {
        Assert.Null(DashboardMath.AverageDays([]));
    }

    [Fact]
    public void Average_IsRoundedToOneDecimal()
    {
        // 3 days and 4.5 days -> 3.75 -> 3.8
        var periods = new[] { (Start, Start.AddDays(3)), (Start, Start.AddDays(4.5)) };

        Assert.Equal(3.8m, DashboardMath.AverageDays(periods));
    }
}
