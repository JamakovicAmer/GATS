using Market.Application.Modules.Jobs.JobPosts.Commands.Create;
using Microsoft.Extensions.Time.Testing;

namespace Market.Tests.JobTests.UnitTests;

/// <summary>
/// Salary range, open positions and deadline rules of a job post, with a fixed "today".
/// </summary>
public class JobPostValidatorUnitTests
{
    private static readonly DateTime Today = new(2026, 12, 13);
    private readonly CreateJobPostCommandValidator _validator =
        new(new FakeTimeProvider(new DateTimeOffset(Today.AddHours(15), TimeSpan.Zero)));

    private static CreateJobPostCommand Command(
        decimal? min = 2000m, decimal? max = 3000m, int positions = 1, DateTime? deadline = null) => new()
    {
        Title = "Junior Angular developer",
        Description = "Opis oglasa",
        CityId = 1,
        JobCategoryId = 1,
        EmploymentTypeId = 1,
        SeniorityLevelId = 1,
        WorkModeId = 1,
        SalaryMin = min,
        SalaryMax = max,
        SalaryCurrencyId = 1,
        OpenPositions = positions,
        ApplicationDeadline = deadline ?? Today.AddDays(30)
    };

    [Fact]
    public void ValidPost_Passes() => Assert.True(_validator.Validate(Command()).IsValid);

    [Fact]
    public void DeadlineToday_Passes() => Assert.True(_validator.Validate(Command(deadline: Today)).IsValid);

    [Theory]
    [InlineData(null, null)]   // no salary at all
    [InlineData(2000, null)]   // only "from"
    [InlineData(null, 3000)]   // only "up to"
    [InlineData(2500, 2500)]   // a fixed amount
    public void SalaryRange_WithOptionalEnds_Passes(int? min, int? max)
    {
        Assert.True(_validator.Validate(Command((decimal?)min, (decimal?)max)).IsValid);
    }

    [Fact]
    public void SalaryMaxBelowMin_Fails() => Assert.False(_validator.Validate(Command(3000m, 2000m)).IsValid);

    [Fact]
    public void SalaryWithThreeDecimals_Fails() => Assert.False(_validator.Validate(Command(2000.555m, 3000m)).IsValid);

    [Theory]
    [InlineData(-1)]   // yesterday
    [InlineData(366)]  // more than a year ahead
    public void DeadlineOutsideAllowedRange_Fails(int daysFromToday)
    {
        Assert.False(_validator.Validate(Command(deadline: Today.AddDays(daysFromToday))).IsValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void OpenPositionsOutOfRange_Fails(int positions) =>
        Assert.False(_validator.Validate(Command(positions: positions)).IsValid);
}
