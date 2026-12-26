namespace Market.Application.Modules.Companies.Dashboard.Queries.Get;

/// <summary>Calculations of the company dashboard, kept pure so they have unit tests.</summary>
public static class DashboardMath
{
    /// <summary>
    /// Average number of days between the two times of each pair, rounded to one decimal (AwayFromZero).
    /// Null when there are no pairs, so the page can say there is no data instead of showing 0.
    /// </summary>
    public static decimal? AverageDays(IEnumerable<(DateTime FromUtc, DateTime ToUtc)> periods)
    {
        var days = periods.Select(p => (p.ToUtc - p.FromUtc).TotalDays).ToList();
        if (days.Count == 0)
            return null;

        return Math.Round((decimal)days.Average(), 1, MidpointRounding.AwayFromZero);
    }
}
