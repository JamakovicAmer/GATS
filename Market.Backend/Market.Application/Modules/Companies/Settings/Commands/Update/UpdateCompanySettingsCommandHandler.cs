namespace Market.Application.Modules.Companies.Settings.Commands.Update;

public sealed class UpdateCompanySettingsCommandHandler(IAppDbContext ctx, ICurrentTenantService tenant)
    : IRequestHandler<UpdateCompanySettingsCommand>
{
    public async Task Handle(UpdateCompanySettingsCommand request, CancellationToken ct)
    {
        var membership = await tenant.RequireMembershipAsync(ct, CompanyRole.Owner);

        if (!await ctx.Currencies.AnyAsync(c => c.Id == request.DefaultCurrencyId && c.IsEnabled, ct))
            throw new MarketNotFoundException($"Valuta (ID={request.DefaultCurrencyId}) nije pronađena.");

        var settings = await ctx.CompanySettings.FirstOrDefaultAsync(ct);
        if (settings is null)
        {
            settings = new CompanySettingsEntity { CompanyId = membership.CompanyId };
            ctx.CompanySettings.Add(settings);
        }

        settings.DefaultCurrencyId = request.DefaultCurrencyId;
        settings.ApplicationReceivedEmailTemplate = request.ApplicationReceivedEmailTemplate.Trim();
        settings.HiredEmailTemplate = request.HiredEmailTemplate.Trim();
        settings.RejectedEmailTemplate = request.RejectedEmailTemplate.Trim();

        await ctx.SaveChangesAsync(ct);
    }
}
