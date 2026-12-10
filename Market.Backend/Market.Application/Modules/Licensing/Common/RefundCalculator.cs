namespace Market.Application.Modules.Licensing.Common;

/// <summary>
/// Pro-rata refund of a cancelled license.
/// <list type="bullet">
/// <item>Only whole unused days are refunded: the day in which the license is cancelled counts as used
/// (unused days = whole days between now and the end, rounded down).</item>
/// <item>The refund is paid in the currency of the original payment and with the original rate, so the
/// company gets back the same currency it paid and no new exchange rate is involved.</item>
/// <item>Amounts are rounded toward zero (truncated) to the decimal places of the currency, so the
/// refund is never more than the exact share of what was paid.</item>
/// <item>The amount in KM is calculated from the KM amount of the payment in the same way, so payments and
/// refunds in reports add up without today's rates.</item>
/// </list>
/// </summary>
public static class RefundCalculator
{
    public static RefundCalculation Calculate(
        decimal paidAmount,
        decimal paidAmountInBase,
        int currencyDecimals,
        DateTime startsAtUtc,
        DateTime endsAtUtc,
        DateTime nowUtc)
    {
        var totalDays = Math.Max(1, (int)Math.Round((endsAtUtc - startsAtUtc).TotalDays));
        var unusedDays = Math.Clamp((int)Math.Floor((endsAtUtc - nowUtc).TotalDays), 0, totalDays);

        var amount = Math.Round(paidAmount * unusedDays / totalDays, currencyDecimals, MidpointRounding.ToZero);
        var amountInBase = Math.Round(paidAmountInBase * unusedDays / totalDays, 2, MidpointRounding.ToZero);

        return new RefundCalculation(totalDays, unusedDays, amount, amountInBase);
    }
}

/// <param name="TotalDays">Length of the license in days.</param>
/// <param name="UnusedDays">Whole days that are refunded.</param>
/// <param name="Amount">Refund in the payment currency.</param>
/// <param name="AmountInBase">The same refund in KM.</param>
public sealed record RefundCalculation(int TotalDays, int UnusedDays, decimal Amount, decimal AmountInBase);
