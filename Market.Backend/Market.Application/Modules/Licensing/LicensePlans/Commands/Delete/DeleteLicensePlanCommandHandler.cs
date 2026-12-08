namespace Market.Application.Modules.Licensing.LicensePlans.Commands.Delete;

public sealed class DeleteLicensePlanCommandHandler(IAppDbContext ctx)
    : IRequestHandler<DeleteLicensePlanCommand>
{
    public async Task Handle(DeleteLicensePlanCommand request, CancellationToken ct)
    {
        var plan = await ctx.LicensePlans.FirstOrDefaultAsync(p => p.Id == request.Id, ct)
            ?? throw new MarketNotFoundException($"Plan (ID={request.Id}) nije pronađen.");

        // Soft delete (see DatabaseContext): the row stays for the history of bought licenses
        ctx.LicensePlans.Remove(plan);
        await ctx.SaveChangesAsync(ct);
    }
}
