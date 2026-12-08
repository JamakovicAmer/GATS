using Market.Application.Modules.Licensing.LicensePlans.Common;

namespace Market.Application.Modules.Licensing.LicensePlans.Commands.Update;

public sealed class UpdateLicensePlanCommandHandler(IAppDbContext ctx)
    : IRequestHandler<UpdateLicensePlanCommand>
{
    public async Task Handle(UpdateLicensePlanCommand request, CancellationToken ct)
    {
        var plan = await ctx.LicensePlans.FirstOrDefaultAsync(p => p.Id == request.Id, ct)
            ?? throw new MarketNotFoundException($"Plan (ID={request.Id}) nije pronađen.");

        await LicensePlanRules.EnsureValidAsync(ctx, request, plan.Id, ct);

        LicensePlanRules.Apply(plan, request);
        await ctx.SaveChangesAsync(ct);
    }
}
