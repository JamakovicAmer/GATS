using Market.Application.Modules.Licensing.Common;

namespace Market.Tests.LicensingTests.UnitTests;

/// <summary>
/// Pro-rata refund: whole unused days only, rounding toward zero.
/// </summary>
public class RefundCalculatorUnitTests
{
    private static readonly DateTime Start = new(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime End = Start.AddDays(30);

    [Fact]
    public void CancelledRightAfterPurchase_TheStartedDayCountsAsUsed()
    {
        var refund = RefundCalculator.Calculate(50m, 97.79m, 2, Start, End, Start.AddMinutes(5));

        Assert.Equal(30, refund.TotalDays);
        Assert.Equal(29, refund.UnusedDays);
        Assert.Equal(48.33m, refund.Amount);       // 50 × 29 / 30 = 48.333…
        Assert.Equal(94.53m, refund.AmountInBase); // 97.79 × 29 / 30 = 94.530…
    }

    [Fact]
    public void Refund_IsRoundedTowardZero()
    {
        // 50 × 19 / 30 = 31.666… → 31.66 (not 31.67)
        var refund = RefundCalculator.Calculate(50m, 97.79m, 2, Start, End, Start.AddDays(10).AddHours(1));

        Assert.Equal(19, refund.UnusedDays);
        Assert.Equal(31.66m, refund.Amount);
    }

    [Fact]
    public void LastDay_NothingIsRefunded()
    {
        var refund = RefundCalculator.Calculate(100m, 195.58m, 2, Start, End, End.AddHours(-3));

        Assert.Equal(0, refund.UnusedDays);
        Assert.Equal(0m, refund.Amount);
        Assert.Equal(0m, refund.AmountInBase);
    }

    [Fact]
    public void CurrencyWithoutDecimals_IsRoundedToWholeUnits()
    {
        // e.g. RSD with 0 decimals: 5000 × 29 / 30 = 4833.33 → 4833
        var refund = RefundCalculator.Calculate(5000m, 83.4m, 0, Start, End, Start.AddHours(1));

        Assert.Equal(4833m, refund.Amount);
    }

    [Fact]
    public void NowBeforeStart_RefundsAtMostTheWholeAmount()
    {
        var refund = RefundCalculator.Calculate(50m, 97.79m, 2, Start, End, Start.AddDays(-5));

        Assert.Equal(30, refund.UnusedDays);
        Assert.Equal(50m, refund.Amount);
    }
}
