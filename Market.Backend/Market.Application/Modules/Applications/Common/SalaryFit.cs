namespace Market.Application.Modules.Applications.Common;

/// <summary>How the desired salary of an applicant relates to the salary range of the job post.</summary>
public enum SalaryFit
{
    /// <summary>The post has no salary, so there is nothing to compare.</summary>
    NoJobSalary = 0,

    /// <summary>The two ranges overlap.</summary>
    InRange = 1,

    /// <summary>Even the lowest desired amount is above the top of the post's range.</summary>
    Above = 2,

    /// <summary>Even the highest desired amount is below the bottom of the post's range.</summary>
    Below = 3
}

/// <summary>
/// Compares two salary ranges in the same currency (the desired salary is converted to the post's currency first).
/// A missing end of the post's range is open: only "from 2.000" means there is no upper limit.
/// </summary>
public static class SalaryComparison
{
    public static SalaryFit Compare(decimal desiredMin, decimal desiredMax, decimal? jobMin, decimal? jobMax)
    {
        if (jobMin is null && jobMax is null)
            return SalaryFit.NoJobSalary;

        if (jobMax is not null && desiredMin > jobMax)
            return SalaryFit.Above;

        if (jobMin is not null && desiredMax < jobMin)
            return SalaryFit.Below;

        return SalaryFit.InRange;
    }
}
