namespace Market.Application.Modules.Companies.Settings.Commands.Update;

/// <summary>Saves the settings of the active company (Owner only). The first save creates the row.</summary>
public sealed class UpdateCompanySettingsCommand : IRequest
{
    public int DefaultCurrencyId { get; set; }
    public string ApplicationReceivedEmailTemplate { get; set; } = string.Empty;
    public string HiredEmailTemplate { get; set; } = string.Empty;
    public string RejectedEmailTemplate { get; set; } = string.Empty;
}
