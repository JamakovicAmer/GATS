using Market.Application.Modules.Applications.Common;

namespace Market.Tests.ApplicationTests.UnitTests;

/// <summary>Desired salary against the post's range (both in the post's currency).</summary>
public class SalaryComparisonTests
{
    [Theory]
    [InlineData(2300, 2700, 2200, 2800, SalaryFit.InRange)]   // inside
    [InlineData(2000, 2300, 2200, 2800, SalaryFit.InRange)]   // overlaps the bottom
    [InlineData(2800, 3500, 2200, 2800, SalaryFit.InRange)]   // touches the top
    [InlineData(2900, 3500, 2200, 2800, SalaryFit.Above)]
    [InlineData(1500, 2100, 2200, 2800, SalaryFit.Below)]
    public void ClosedRange(decimal desiredMin, decimal desiredMax, decimal jobMin, decimal jobMax, SalaryFit expected)
    {
        Assert.Equal(expected, SalaryComparison.Compare(desiredMin, desiredMax, jobMin, jobMax));
    }

    [Fact]
    public void MissingEnd_IsOpen()
    {
        Assert.Equal(SalaryFit.InRange, SalaryComparison.Compare(9000, 10000, 2000, null));
        Assert.Equal(SalaryFit.Below, SalaryComparison.Compare(1000, 1500, 2000, null));
        Assert.Equal(SalaryFit.InRange, SalaryComparison.Compare(100, 200, null, 3000));
        Assert.Equal(SalaryFit.Above, SalaryComparison.Compare(3100, 3500, null, 3000));
    }

    [Fact]
    public void PostWithoutSalary_HasNothingToCompare()
    {
        Assert.Equal(SalaryFit.NoJobSalary, SalaryComparison.Compare(2000, 3000, null, null));
    }
}
