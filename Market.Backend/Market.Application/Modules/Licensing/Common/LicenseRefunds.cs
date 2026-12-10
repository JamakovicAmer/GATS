using Market.Domain.Entities.Licensing;

namespace Market.Application.Modules.Licensing.Common;

/// <summary>
/// Loads the valid license of the active company with its payment and calculates the refund.
/// Shared by the refund preview and the cancellation, so both always show the same amount.
/// </summary>
internal static class LicenseRefunds
{
    public sealed record Context(
        CompanyLicenseEntity License,
        PaymentTransactionEntity? Payment,
        string? CurrencyCode,
        RefundCalculation? Refund);

    public static async Task<Context> LoadAsync(IAppDbContext ctx, DateTime nowUtc, bool track, CancellationToken ct)
    {
        var query = track ? ctx.CompanyLicenses : ctx.CompanyLicenses.AsNoTracking();

        var license = await query
            .ValidAt(nowUtc)
            .OrderByDescending(l => l.EndsAtUtc)
            .FirstOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException("Firma nema aktivnu licencu.");

        // a free license has no payment, so there is nothing to refund
        var payment = await ctx.PaymentTransactions
            .AsNoTracking()
            .Include(t => t.Currency)
            .Where(t => t.CompanyLicenseId == license.Id && t.Type == PaymentTransactionType.Payment)
            .FirstOrDefaultAsync(ct);

        if (payment is null)
            return new Context(license, null, null, null);

        var refund = RefundCalculator.Calculate(
            payment.Amount,
            payment.AmountInBase,
            payment.Currency!.DecimalPlaces,
            license.StartsAtUtc,
            license.EndsAtUtc,
            nowUtc);

        return new Context(license, payment, payment.Currency.Code, refund);
    }
}
