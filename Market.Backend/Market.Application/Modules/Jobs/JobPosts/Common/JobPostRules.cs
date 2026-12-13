using Market.Domain.Entities.Jobs;

namespace Market.Application.Modules.Jobs.JobPosts.Common;

/// <summary>
/// Rules of a job post that need the database, shared by create and update.
/// </summary>
internal static class JobPostRules
{
    /// <summary>Unknown lookup value or currency → 404, so a wrong id never reaches the foreign key.</summary>
    public static async Task EnsureReferencesExistAsync(IAppDbContext ctx, JobPostCommandBase command, CancellationToken ct)
    {
        if (!await ctx.Cities.AnyAsync(x => x.Id == command.CityId, ct))
            throw new MarketNotFoundException($"Grad (ID={command.CityId}) nije pronađen.");
        if (!await ctx.JobCategories.AnyAsync(x => x.Id == command.JobCategoryId, ct))
            throw new MarketNotFoundException($"Kategorija posla (ID={command.JobCategoryId}) nije pronađena.");
        if (!await ctx.EmploymentTypes.AnyAsync(x => x.Id == command.EmploymentTypeId, ct))
            throw new MarketNotFoundException($"Vrsta zaposlenja (ID={command.EmploymentTypeId}) nije pronađena.");
        if (!await ctx.SeniorityLevels.AnyAsync(x => x.Id == command.SeniorityLevelId, ct))
            throw new MarketNotFoundException($"Nivo iskustva (ID={command.SeniorityLevelId}) nije pronađen.");
        if (!await ctx.WorkModes.AnyAsync(x => x.Id == command.WorkModeId, ct))
            throw new MarketNotFoundException($"Način rada (ID={command.WorkModeId}) nije pronađen.");
        if (!await ctx.Currencies.AnyAsync(x => x.Id == command.SalaryCurrencyId && x.IsEnabled, ct))
            throw new MarketNotFoundException($"Valuta (ID={command.SalaryCurrencyId}) nije pronađena.");
    }

    public static void Apply(JobPostEntity post, JobPostCommandBase command)
    {
        post.Title = command.Title.Trim();
        post.Description = command.Description.Trim();
        post.CityId = command.CityId;
        post.JobCategoryId = command.JobCategoryId;
        post.EmploymentTypeId = command.EmploymentTypeId;
        post.SeniorityLevelId = command.SeniorityLevelId;
        post.WorkModeId = command.WorkModeId;
        post.SalaryMin = command.SalaryMin;
        post.SalaryMax = command.SalaryMax;
        post.SalaryCurrencyId = command.SalaryCurrencyId;
        post.IsSalaryGross = command.IsSalaryGross;
        post.IsSalaryPublic = command.IsSalaryPublic;
        post.OpenPositions = command.OpenPositions;
        post.ApplicationDeadlineUtc = EndOfDayUtc(command.ApplicationDeadline);
    }

    /// <summary>Applications are accepted until the end of the chosen day (23:59:59.999 UTC).</summary>
    public static DateTime EndOfDayUtc(DateTime date) =>
        DateTime.SpecifyKind(date.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
}
