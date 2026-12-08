using Market.Domain.Common;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Companies;

/// <summary>
/// Membership of a user in a company, with the user's role and employee code in that company.
/// </summary>
public class CompanyMemberEntity : BaseEntity, ITenantEntity
{
    public int CompanyId { get; set; }
    public CompanyEntity? Company { get; set; }

    public int UserId { get; set; }
    public MarketUserEntity? User { get; set; }

    /// <summary>
    /// Employee code inside the company, e.g. "0001"; unique per company, not globally.
    /// </summary>
    public string EmployeeCode { get; set; } = string.Empty;

    public CompanyRole Role { get; set; }

    public DateTime JoinedAtUtc { get; set; }

    /// <summary>
    /// A deactivated member keeps the history (notes, ratings) but cannot sign in to the company.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int EmployeeCodeMaxLength = 20;

        /// <summary>Codes are numbered per company: 0001, 0002...</summary>
        public const int EmployeeCodeDigits = 4;
    }
}
