using Market.Application.Modules.Licensing.Common;

namespace Market.Application.Modules.Licensing.Licenses.Queries.RefundPreview;

public sealed class GetRefundPreviewQueryHandler(IAppDbContext ctx, ICurrentTenantService tenant, TimeProvider time)
    : IRequestHandler<GetRefundPreviewQuery, GetRefundPreviewQueryDto>
{
    public async Task<GetRefundPreviewQueryDto> Handle(GetRefundPreviewQuery request, CancellationToken ct)
    {
        await tenant.RequireMembershipAsync(ct, CompanyRole.Owner);
        var nowUtc = time.GetUtcNow().UtcDateTime;

        var (license, payment, currency, refund) = await LicenseRefunds.LoadAsync(ctx, nowUtc, track: false, ct);

        return new GetRefundPreviewQueryDto
        {
            LicenseId = license.Id,
            PlanName = license.PlanName,
            IsFree = license.IsFree,
            TotalDays = refund?.TotalDays ?? (int)Math.Round((license.EndsAtUtc - license.StartsAtUtc).TotalDays),
            UnusedDays = refund?.UnusedDays ?? 0,
            PaidAmount = payment?.Amount ?? 0m,
            RefundAmount = refund?.Amount ?? 0m,
            Currency = currency
        };
    }
}
