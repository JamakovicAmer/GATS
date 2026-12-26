namespace Market.Application.Modules.Companies.Settings.Queries.Get;

/// <summary>Settings of the active company (every member; the job post form needs the default currency).</summary>
public sealed class GetCompanySettingsQuery : IRequest<GetCompanySettingsQueryDto>;

public sealed class GetCompanySettingsQueryDto
{
    public required int DefaultCurrencyId { get; init; }
    public required string ApplicationReceivedEmailTemplate { get; init; }
    public required string HiredEmailTemplate { get; init; }
    public required string RejectedEmailTemplate { get; init; }

    /// <summary>Default texts, for the "restore the default text" buttons.</summary>
    public required string DefaultApplicationReceivedEmailTemplate { get; init; }
    public required string DefaultHiredEmailTemplate { get; init; }
    public required string DefaultRejectedEmailTemplate { get; init; }
}
