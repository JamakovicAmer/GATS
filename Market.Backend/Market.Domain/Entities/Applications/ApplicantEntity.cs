using Market.Domain.Common;
using Market.Domain.Entities.Companies;
using Market.Domain.Entities.Lookups;

namespace Market.Domain.Entities.Applications;

/// <summary>
/// A person who applied to a company. Applicants belong to one company (no global candidate account):
/// the same email applying to two companies gives two separate applicants. Within a company the email is unique,
/// so a second application to another post of the same company reuses the applicant.
/// </summary>
public class ApplicantEntity : BaseEntity, ITenantEntity
{
    public int CompanyId { get; set; }
    public CompanyEntity? Company { get; set; }

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    /// <summary>Stored trimmed and in lower case, so the duplicate check does not depend on letter case.</summary>
    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public int CityId { get; set; }
    public CityEntity? City { get; set; }

    public string? LinkedInUrl { get; set; }
    public string? PortfolioUrl { get; set; }

    public List<ApplicationEntity> Applications { get; set; } = [];

    public static class Constraints
    {
        public const int NameMaxLength = 100;
        public const int EmailMaxLength = 200;
        public const int PhoneMaxLength = 30;
        public const int UrlMaxLength = 300;
    }
}
