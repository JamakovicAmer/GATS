using Market.Application.Modules.Licensing.LicensePlans.Common;
using Market.Domain.Entities.Licensing;

namespace Market.Application.Modules.Licensing.LicensePlans.Commands.Create;

public sealed class CreateLicensePlanCommandHandler(IAppDbContext ctx)
    : IRequestHandler<CreateLicensePlanCommand, int>
{
    public async Task<int> Handle(CreateLicensePlanCommand request, CancellationToken ct)
    {
        await LicensePlanRules.EnsureValidAsync(ctx, request, currentPlanId: null, ct);

        var plan = new LicensePlanEntity();
        LicensePlanRules.Apply(plan, request);

        ctx.LicensePlans.Add(plan);
        await ctx.SaveChangesAsync(ct);

        return plan.Id;
    }
}
