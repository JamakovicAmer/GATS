using Market.Application.Modules.Licensing.Common;
using Market.Domain.Entities.Licensing;

namespace Market.Application.Modules.Licensing.Licenses.Commands.Cancel;

/// <summary>
/// The refund is simulated like the payment. Rules (unused whole days, original currency and rate,
/// rounding toward zero) are described in <see cref="RefundCalculator"/>.
/// </summary>
public sealed class CancelLicenseCommandHandler(IAppDbContext ctx, ICurrentTenantService tenant, TimeProvider time)
    : IRequestHandler<CancelLicenseCommand, CancelLicenseCommandDto>
{
    public async Task<CancelLicenseCommandDto> Handle(CancelLicenseCommand request, CancellationToken ct)
    {
        var membership = await tenant.RequireMembershipAsync(ct, CompanyRole.Owner);
        var nowUtc = time.GetUtcNow().UtcDateTime;

        var (license, payment, currency, refund) = await LicenseRefunds.LoadAsync(ctx, nowUtc, track: true, ct);

        license.Status = LicenseStatus.Cancelled;
        license.CancelledAtUtc = nowUtc;

        PaymentTransactionEntity? refundTransaction = null;
        if (payment is not null && refund is not null && refund.Amount > 0)
        {
            refundTransaction = new PaymentTransactionEntity
            {
                CompanyId = membership.CompanyId,
                CompanyLicenseId = license.Id,
                Type = PaymentTransactionType.Refund,
                CurrencyId = payment.CurrencyId,
                Amount = refund.Amount,
                // the original rates: the refund does not depend on today's rate
                ExchangeRate = payment.ExchangeRate,
                RateToBase = payment.RateToBase,
                RateDateUtc = payment.RateDateUtc,
                AmountInBase = refund.AmountInBase,
                Reference = LicensingRules.NewReference("REF", nowUtc),
                RelatedTransactionId = payment.Id,
                CreatedByUserId = membership.UserId
            };
            ctx.PaymentTransactions.Add(refundTransaction);
        }

        await ctx.SaveChangesAsync(ct);

        return new CancelLicenseCommandDto
        {
            LicenseId = license.Id,
            UnusedDays = refund?.UnusedDays ?? 0,
            RefundAmount = refundTransaction?.Amount ?? 0m,
            Currency = currency,
            RefundReference = refundTransaction?.Reference
        };
    }
}
