using Market.Application.Modules.Licensing.Common;

namespace Market.Application.Modules.Licensing.Licenses.Queries.ListOffers;

/// <summary>
/// The price shown here is informative: the purchase converts again with the rate valid at that moment
/// and stores that rate with the payment.
/// </summary>
public sealed class ListLicenseOffersQueryHandler(
    IAppDbContext ctx,
    ICurrencyConverter converter,
    ICurrentTenantService tenant)
    : IRequestHandler<ListLicenseOffersQuery, ListLicenseOffersQueryDto>
{
    public async Task<ListLicenseOffersQueryDto> Handle(ListLicenseOffersQuery request, CancellationToken ct)
    {
        await tenant.RequireMembershipAsync(ct, CompanyRole.Owner);

        var currency = request.Currency.Trim().ToUpperInvariant();

        var plans = await ctx.LicensePlans
            .AsNoTracking()
            .Where(p => p.IsActive)
            .OrderBy(p => p.SortOrder)
            .ThenBy(p => p.Id)
            .Select(p => new
            {
                p.Id,
                p.Name,
                p.Description,
                p.DurationDays,
                p.MaxActiveJobPosts,
                p.IsFree,
                p.Price,
                PlanCurrency = p.PriceCurrency!.Code
            })
            .ToListAsync(ct);

        var offers = new List<LicenseOfferDto>(plans.Count);
        foreach (var plan in plans)
        {
            // No rate for the currency → 409 from the converter (the administrator has to enter one)
            var converted = await converter.ConvertAsync(plan.Price, plan.PlanCurrency, currency, ct: ct);

            offers.Add(new LicenseOfferDto
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                MaxActiveJobPosts = plan.MaxActiveJobPosts,
                IsFree = plan.IsFree,
                PlanPrice = plan.Price,
                PlanCurrency = plan.PlanCurrency,
                Price = converted.ConvertedAmount,
                Rate = converted.Rate,
                RateDateUtc = converted.RateDateUtc
            });
        }

        return new ListLicenseOffersQueryDto
        {
            Currency = currency,
            PaymentCurrencies = LicensingRules.PaymentCurrencies,
            Plans = offers
        };
    }
}
