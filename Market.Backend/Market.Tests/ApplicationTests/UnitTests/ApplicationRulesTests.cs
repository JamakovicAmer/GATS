using Market.Application.Modules.Applications.Common;

namespace Market.Tests.ApplicationTests.UnitTests;

/// <summary>When a hire fills all open positions of a job post (#30).</summary>
public class ApplicationRulesTests
{
    [Theory]
    [InlineData(0, 1, true)]   // one position, first hire
    [InlineData(0, 2, false)]  // two positions, first hire
    [InlineData(1, 2, true)]   // two positions, second hire
    [InlineData(3, 2, true)]   // more hires than positions still counts as filled
    public void FillsAllPositions(int hiredBefore, int openPositions, bool expected)
    {
        Assert.Equal(expected, ApplicationRules.FillsAllPositions(hiredBefore, openPositions));
    }
}
