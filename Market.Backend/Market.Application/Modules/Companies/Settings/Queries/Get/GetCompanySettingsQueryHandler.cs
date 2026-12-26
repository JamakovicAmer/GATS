using Market.Application.Modules.Applications.Common;

namespace Market.Application.Modules.Companies.Settings.Queries.Get;

public sealed class GetCompanySettingsQueryHandler(IAppDbContext ctx, ICurrentTenantService tenant)
    : IRequestHandler<GetCompanySettingsQuery, GetCompanySettingsQueryDto>
{
    public async Task<GetCompanySettingsQueryDto> Handle(GetCompanySettingsQuery request, CancellationToken ct)
    {
        await tenant.RequireMembershipAsync(ct);

        var settings = await ctx.CompanySettings.AsNoTracking().FirstOrDefaultAsync(ct);

        // a company that never saved settings gets the base currency (KM) and the default texts
        var defaultCurrencyId = settings?.DefaultCurrencyId
            ?? await ctx.Currencies.Where(c => c.IsBase).Select(c => c.Id).FirstAsync(ct);

        return new GetCompanySettingsQueryDto
        {
            DefaultCurrencyId = defaultCurrencyId,
            ApplicationReceivedEmailTemplate = settings?.ApplicationReceivedEmailTemplate ?? CandidateEmails.DefaultApplicationReceived,
            HiredEmailTemplate = settings?.HiredEmailTemplate ?? CandidateEmails.DefaultHired,
            RejectedEmailTemplate = settings?.RejectedEmailTemplate ?? CandidateEmails.DefaultRejected,
            DefaultApplicationReceivedEmailTemplate = CandidateEmails.DefaultApplicationReceived,
            DefaultHiredEmailTemplate = CandidateEmails.DefaultHired,
            DefaultRejectedEmailTemplate = CandidateEmails.DefaultRejected
        };
    }
}
