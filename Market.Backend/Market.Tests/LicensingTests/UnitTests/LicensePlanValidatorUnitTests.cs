using Market.Application.Modules.Licensing.LicensePlans.Commands.Create;

namespace Market.Tests.LicensingTests.UnitTests;

/// <summary>
/// Price, duration and limit rules of a license plan (no database needed).
/// </summary>
public class LicensePlanValidatorUnitTests
{
    private readonly CreateLicensePlanCommandValidator _validator = new();

    private static CreateLicensePlanCommand Command(
        decimal price = 50m, bool isFree = false, int durationDays = 30, int? maxPosts = 5) => new()
    {
        Name = "Basic",
        Price = price,
        PriceCurrencyId = 2,
        DurationDays = durationDays,
        MaxActiveJobPosts = maxPosts,
        IsFree = isFree,
        IsActive = true
    };

    [Fact]
    public void ValidPaidPlan_Passes() => Assert.True(_validator.Validate(Command()).IsValid);

    [Fact]
    public void FreePlanWithZeroPrice_Passes() => Assert.True(_validator.Validate(Command(price: 0m, isFree: true)).IsValid);

    [Fact]
    public void UnlimitedPosts_Passes() => Assert.True(_validator.Validate(Command(maxPosts: null)).IsValid);

    [Theory]
    [InlineData(0, 30)]   // limit 0 would mean "nothing can be published": use null for unlimited instead
    [InlineData(5, 0)]    // duration of 0 days
    [InlineData(5, 400)]  // longer than a year
    public void InvalidLimitOrDuration_Fails(int maxPosts, int durationDays)
    {
        Assert.False(_validator.Validate(Command(durationDays: durationDays, maxPosts: maxPosts)).IsValid);
    }
}
