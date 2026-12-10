using Market.Application.Modules.Licensing.Common;
using Market.Domain.Entities.Licensing;

namespace Market.Application.Modules.Licensing.Licenses.Commands.Purchase;

/// <summary>
/// The payment is simulated: there is no payment provider, so it always succeeds.
/// A company has at most one valid license; to change the plan the owner cancels the current one first (refund).
/// </summary>
public sealed class PurchaseLicenseCommandHandler(
    IAppDbContext ctx,
    ICurrentTenantService tenant,
    ICurrencyConverter converter,
    TimeProvider time)
    : IRequestHandler<PurchaseLicenseCommand, PurchaseLicenseCommandDto>
{
    public async Task<PurchaseLicenseCommandDto> Handle(PurchaseLicenseCommand request, CancellationToken ct)
    {
        var membership = await tenant.RequireMembershipAsync(ct, CompanyRole.Owner);
        var nowUtc = time.GetUtcNow().UtcDateTime;
        var currencyCode = request.Currency.Trim().ToUpperInvariant();

        var plan = await ctx.LicensePlans
            .Include(p => p.PriceCurrency)
            .FirstOrDefaultAsync(p => p.Id == request.LicensePlanId && p.IsActive, ct)
            ?? throw new MarketNotFoundException($"Plan (ID={request.LicensePlanId}) nije pronađen.");

        if (plan.IsFree)
            throw new MarketConflictException("Besplatan plan se ne plaća; aktivirajte ga kao probni period.");

        if (await ctx.CompanyLicenses.ValidAt(nowUtc).AnyAsync(ct))
            throw new MarketConflictException("Firma već ima aktivnu licencu. Otkažite je prije kupovine novog plana.");

        // Same conversion as the offer; no rate for the currency → 409 from the converter
        var conversion = await converter.ConvertAsync(plan.Price, plan.PriceCurrency!.Code, currencyCode, nowUtc, ct);

        if (conversion.ConvertedAmount != request.ExpectedAmount)
            throw new MarketConflictException(
                $"Cijena se u međuvremenu promijenila i sada iznosi {conversion.ConvertedAmount:0.00} {currencyCode}. Provjerite iznos i potvrdite ponovo.");

        var currencyId = await ctx.Currencies
            .Where(c => c.Code == currencyCode)
            .Select(c => c.Id)
            .FirstAsync(ct);

        var license = new CompanyLicenseEntity
        {
            CompanyId = membership.CompanyId,
            LicensePlanId = plan.Id,
            PlanName = plan.Name,
            PlanPrice = plan.Price,
            PlanCurrencyId = plan.PriceCurrencyId,
            MaxActiveJobPosts = plan.MaxActiveJobPosts,
            IsFree = false,
            StartsAtUtc = nowUtc,
            EndsAtUtc = nowUtc.AddDays(plan.DurationDays),
            Status = LicenseStatus.Active
        };

        var payment = new PaymentTransactionEntity
        {
            CompanyId = membership.CompanyId,
            CompanyLicense = license,
            Type = PaymentTransactionType.Payment,
            CurrencyId = currencyId,
            Amount = conversion.ConvertedAmount,
            ExchangeRate = conversion.Rate,
            RateToBase = conversion.ToRateToBase,
            RateDateUtc = conversion.RateDateUtc,
            AmountInBase = LicensingRules.ToBase(plan.Price, conversion.FromRateToBase),
            Reference = LicensingRules.NewReference("SIM", nowUtc),
            CreatedByUserId = membership.UserId
        };

        ctx.CompanyLicenses.Add(license);
        ctx.PaymentTransactions.Add(payment);
        await ctx.SaveChangesAsync(ct);

        return new PurchaseLicenseCommandDto
        {
            LicenseId = license.Id,
            TransactionId = payment.Id,
            Reference = payment.Reference,
            Amount = payment.Amount,
            Currency = currencyCode,
            EndsAtUtc = license.EndsAtUtc
        };
    }
}
