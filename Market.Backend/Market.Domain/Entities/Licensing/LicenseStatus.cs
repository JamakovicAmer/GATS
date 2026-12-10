namespace Market.Domain.Entities.Licensing;

/// <summary>
/// Stored status of a company license. "Expired" is not stored: an active license whose
/// <see cref="CompanyLicenseEntity.EndsAtUtc"/> has passed is simply no longer valid.
/// </summary>
public enum LicenseStatus
{
    Active = 1,
    Cancelled = 2
}
