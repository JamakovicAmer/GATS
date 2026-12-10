namespace Market.Application.Modules.Licensing.Licenses.Queries.ListOffers;

/// <summary>
/// Active license plans with the price converted to the currency the company wants to pay in.
/// </summary>
public sealed class ListLicenseOffersQuery : IRequest<ListLicenseOffersQueryDto>
{
    /// <summary>Payment currency (BAM, EUR or USD); default BAM.</summary>
    public string Currency { get; init; } = "BAM";
}
