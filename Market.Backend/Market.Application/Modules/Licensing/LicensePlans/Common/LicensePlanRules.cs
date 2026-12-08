using Market.Domain.Entities.Licensing;

namespace Market.Application.Modules.Licensing.LicensePlans.Common;

/// <summary>
/// Plan rules that need the database, shared by create and update.
/// </summary>
internal static class LicensePlanRules
{
    public static async Task EnsureValidAsync(
        IAppDbContext ctx, LicensePlanCommandBase command, int? currentPlanId, CancellationToken ct)
    {
        if (!await ctx.Currencies.AnyAsync(c => c.Id == command.PriceCurrencyId && c.IsEnabled, ct))
            throw new MarketNotFoundException($"Valuta (ID={command.PriceCurrencyId}) nije pronađena.");

        var name = command.Name.Trim().ToLower();
        if (await ctx.LicensePlans.AnyAsync(p => p.Id != currentPlanId && p.Name.ToLower() == name, ct))
            throw new MarketConflictException("Plan s ovim nazivom već postoji.");

        // "Free plan once per company" needs exactly one free plan to check against
        if (command.IsFree && await ctx.LicensePlans.AnyAsync(p => p.Id != currentPlanId && p.IsFree, ct))
            throw new MarketConflictException("Besplatan plan već postoji; može postojati samo jedan.");
    }

    public static void Apply(LicensePlanEntity plan, LicensePlanCommandBase command)
    {
        plan.Name = command.Name.Trim();
        plan.Description = command.Description.TrimToNull();
        plan.Price = command.Price;
        plan.PriceCurrencyId = command.PriceCurrencyId;
        plan.DurationDays = command.DurationDays;
        plan.MaxActiveJobPosts = command.MaxActiveJobPosts;
        plan.IsFree = command.IsFree;
        plan.IsActive = command.IsActive;
        plan.SortOrder = command.SortOrder;
    }
}
