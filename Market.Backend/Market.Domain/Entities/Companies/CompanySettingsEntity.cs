using Market.Domain.Common;
using Market.Domain.Entities.Finance;

namespace Market.Domain.Entities.Companies;

/// <summary>
/// Settings of a company (one row per company, created on the first save; until then the defaults apply).
/// The email templates are plain text with the placeholders {ime}, {oglas} and {firma}.
/// </summary>
public class CompanySettingsEntity : BaseEntity, ITenantEntity
{
    public int CompanyId { get; set; }
    public CompanyEntity? Company { get; set; }

    /// <summary>Currency suggested for the salary of a new job post.</summary>
    public int DefaultCurrencyId { get; set; }
    public CurrencyEntity? DefaultCurrency { get; set; }

    /// <summary>Reserved for applications without a job post (#37); not shown in the UI yet.</summary>
    public bool AllowOpenApplications { get; set; }

    public string ApplicationReceivedEmailTemplate { get; set; } = string.Empty;
    public string HiredEmailTemplate { get; set; } = string.Empty;
    public string RejectedEmailTemplate { get; set; } = string.Empty;

    public static class Constraints
    {
        public const int EmailTemplateMaxLength = 4000;
    }
}
