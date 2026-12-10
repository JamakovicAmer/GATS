using Market.Application.Modules.Licensing.Common;
using Market.Domain.Entities.Licensing;

namespace Market.Tests.LicensingTests.UnitTests;

/// <summary>
/// Rounding of the amount in KM, payment currencies and the validity of a license.
/// </summary>
public class LicensingRulesUnitTests
{
    [Theory]
    [InlineData(50, 1.95583, 97.79)]    // 97.7915
    [InlineData(100, 1.95583, 195.58)]  // 195.583
    [InlineData(250, 1.95583, 488.96)]  // 488.9575
    [InlineData(0.5, 1.01, 0.51)]       // 0.505 → away from zero
    public void ToBase_RoundsTo2DecimalsAwayFromZero(decimal price, decimal rate, decimal expected)
    {
        Assert.Equal(expected, LicensingRules.ToBase(price, rate));
    }

    [Theory]
    [InlineData("BAM", true)]
    [InlineData("eur", true)]
    [InlineData(" USD ", true)]
    [InlineData("CHF", false)]
    [InlineData(null, false)]
    public void IsPaymentCurrency(string? code, bool expected)
    {
        Assert.Equal(expected, LicensingRules.IsPaymentCurrency(code));
    }

    [Fact]
    public void License_IsValidOnlyBetweenStartAndEnd_AndWhileActive()
    {
        var start = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);
        var license = new CompanyLicenseEntity { StartsAtUtc = start, EndsAtUtc = start.AddDays(30), Status = LicenseStatus.Active };

        Assert.True(license.IsValidAt(start));
        Assert.True(license.IsValidAt(start.AddDays(29)));
        Assert.False(license.IsValidAt(start.AddDays(30)));   // end is exclusive
        Assert.False(license.IsValidAt(start.AddSeconds(-1)));

        license.Status = LicenseStatus.Cancelled;
        Assert.False(license.IsValidAt(start.AddDays(1)));
    }

    [Fact]
    public void NewReference_HasPrefixDateAndRandomPart()
    {
        var now = new DateTime(2026, 12, 6, 10, 0, 0, DateTimeKind.Utc);

        var a = LicensingRules.NewReference("SIM", now);
        var b = LicensingRules.NewReference("SIM", now);

        Assert.Matches("^SIM-20261206-[0-9A-F]{8}$", a);
        Assert.NotEqual(a, b);
    }
}
