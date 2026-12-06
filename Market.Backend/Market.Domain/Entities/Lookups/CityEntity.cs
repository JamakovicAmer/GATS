namespace Market.Domain.Entities.Lookups;

/// <summary>
/// City used for job posts and company profiles.
/// </summary>
public class CityEntity : LookupEntity
{
    /// <summary>
    /// ISO 3166-1 alpha-2 country code in upper case, e.g. "BA".
    /// </summary>
    public string CountryCode { get; set; } = string.Empty;

    public const int CountryCodeLength = 2;
}
