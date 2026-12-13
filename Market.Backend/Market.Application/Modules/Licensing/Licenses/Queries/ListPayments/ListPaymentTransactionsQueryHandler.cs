namespace Market.Application.Modules.Licensing.Licenses.Queries.ListPayments;

public sealed class ListPaymentTransactionsQueryHandler(IAppDbContext ctx, ICurrentTenantService tenant)
    : IRequestHandler<ListPaymentTransactionsQuery, PageResult<ListPaymentTransactionsQueryDto>>
{
    public async Task<PageResult<ListPaymentTransactionsQueryDto>> Handle(
        ListPaymentTransactionsQuery request, CancellationToken ct)
    {
        await tenant.RequireMembershipAsync(ct, CompanyRole.Owner);

        // the tenant filter limits this to the active company
        var q = ctx.PaymentTransactions.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            q = q.Where(t => t.Reference.ToLower().Contains(search)
                             || t.CompanyLicense!.PlanName.ToLower().Contains(search));
        }

        if (request.Type is not null)
            q = q.Where(t => t.Type == request.Type);

        if (!string.IsNullOrWhiteSpace(request.Currency))
        {
            var code = request.Currency.Trim().ToUpper();
            q = q.Where(t => t.Currency!.Code == code);
        }

        // whole days: from the start of FromUtc to the end of ToUtc
        if (request.FromUtc is not null)
        {
            var from = request.FromUtc.Value.Date;
            q = q.Where(t => t.CreatedAtUtc >= from);
        }

        if (request.ToUtc is not null)
        {
            var toExclusive = request.ToUtc.Value.Date.AddDays(1);
            q = q.Where(t => t.CreatedAtUtc < toExclusive);
        }

        var projected = q
            .OrderByDescending(t => t.CreatedAtUtc)
            .ThenByDescending(t => t.Id)
            .Select(t => new ListPaymentTransactionsQueryDto
            {
                Id = t.Id,
                CreatedAtUtc = t.CreatedAtUtc,
                Type = t.Type,
                Reference = t.Reference,
                PlanName = t.CompanyLicense!.PlanName,
                Amount = t.Amount,
                Currency = t.Currency!.Code,
                ExchangeRate = t.ExchangeRate,
                RateToBase = t.RateToBase,
                AmountInBase = t.AmountInBase,
                RelatedReference = t.RelatedTransaction != null ? t.RelatedTransaction.Reference : null,
                CreatedBy = t.CreatedByUser!.Firstname + " " + t.CreatedByUser.Lastname
            });

        return await PageResult<ListPaymentTransactionsQueryDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}
