using Market.Domain.Entities.Licensing;

namespace Market.Application.Modules.Licensing.Common;

public static class LicenseQueryExtensions
{
    /// <summary>
    /// Licenses that are valid at <paramref name="nowUtc"/> (active and not expired).
    /// Same rule as <see cref="CompanyLicenseEntity.IsValidAt"/>, written so that EF can translate it.
    /// </summary>
    public static IQueryable<CompanyLicenseEntity> ValidAt(this IQueryable<CompanyLicenseEntity> licenses, DateTime nowUtc) =>
        licenses.Where(l => l.Status == LicenseStatus.Active && l.StartsAtUtc <= nowUtc && nowUtc < l.EndsAtUtc);
}
