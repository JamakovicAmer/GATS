using Market.Application.Modules.Applications.Common;

namespace Market.Application.Modules.Companies.Settings.Common;

/// <summary>Reads a company's settings with the defaults for a company that never saved them.</summary>
public static class CompanySettingsReader
{
    /// <summary>
    /// Email template of the company, or the default text. Works without a current company (the public application
    /// form is anonymous), so the tenant filter is skipped and the company is chosen by id.
    /// </summary>
    public static async Task<string> GetEmailTemplateAsync(IAppDbContext ctx, int companyId, CandidateEmailKind kind, CancellationToken ct)
    {
        var settings = await ctx.CompanySettings
            .IgnoreQueryFilters([QueryFilters.Tenant])
            .AsNoTracking()
            .Where(s => s.CompanyId == companyId)
            .Select(s => new { s.ApplicationReceivedEmailTemplate, s.HiredEmailTemplate, s.RejectedEmailTemplate })
            .FirstOrDefaultAsync(ct);

        var template = kind switch
        {
            CandidateEmailKind.ApplicationReceived => settings?.ApplicationReceivedEmailTemplate,
            CandidateEmailKind.Hired => settings?.HiredEmailTemplate,
            CandidateEmailKind.Rejected => settings?.RejectedEmailTemplate,
            _ => null
        };

        return string.IsNullOrWhiteSpace(template) ? CandidateEmails.DefaultTemplate(kind) : template;
    }
}
