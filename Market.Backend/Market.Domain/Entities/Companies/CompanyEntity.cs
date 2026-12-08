using Market.Domain.Common;
using Market.Domain.Entities.Lookups;

namespace Market.Domain.Entities.Companies;

/// <summary>
/// A company (tenant) that publishes job posts. Created together with its owner during company registration.
/// </summary>
public class CompanyEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// URL-friendly unique name used in public links, e.g. "celik-d-o-o".
    /// </summary>
    public string Slug { get; set; } = string.Empty;

    /// <summary>Public profile text; filled in later in the company profile. (optional)</summary>
    public string? Description { get; set; }

    /// <summary>(optional)</summary>
    public string? Mission { get; set; }

    /// <summary>(optional)</summary>
    public string? Vision { get; set; }

    public int IndustryId { get; set; }
    public IndustryEntity? Industry { get; set; }

    /// <summary>Approximate number of employees.</summary>
    public int EmployeeCount { get; set; }

    /// <summary>(optional)</summary>
    public int? FoundedYear { get; set; }

    /// <summary>Absolute http(s) address. (optional)</summary>
    public string? Website { get; set; }

    /// <summary>Contact email of the company (not a login).</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>(optional)</summary>
    public string? Phone { get; set; }

    public string Address { get; set; } = string.Empty;

    public int CityId { get; set; }
    public CityEntity? City { get; set; }

    public string? LogoUrl { get; set; }
    public string? CoverImageUrl { get; set; }
    public string? LinkedInUrl { get; set; }
    public string? FacebookUrl { get; set; }
    public string? InstagramUrl { get; set; }

    /// <summary>
    /// An inactive company cannot publish job posts and is hidden from the public pages.
    /// </summary>
    public bool IsActive { get; set; }

    public ICollection<CompanyMemberEntity> Members { get; private set; } = new List<CompanyMemberEntity>();

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int NameMaxLength = 150;
        public const int SlugMaxLength = 150;
        public const int DescriptionMaxLength = 4000;
        public const int MissionMaxLength = 1000;
        public const int VisionMaxLength = 1000;
        public const int WebsiteMaxLength = 300;
        public const int EmailMaxLength = 200;
        public const int PhoneMaxLength = 30;
        public const int AddressMaxLength = 200;
        public const int ImageUrlMaxLength = 500;
        public const int SocialUrlMaxLength = 300;
        public const int MinEmployeeCount = 1;
        public const int MaxEmployeeCount = 1_000_000;
        public const int MinFoundedYear = 1800;
    }
}
