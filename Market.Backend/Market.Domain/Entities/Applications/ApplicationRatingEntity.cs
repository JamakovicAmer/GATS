using Market.Domain.Common;
using Market.Domain.Entities.Companies;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Applications;

/// <summary>
/// Rating of an application by one team member (1 to 5). Every member has at most one rating per application
/// and changes it instead of adding a new one; the page shows the average of all members.
/// </summary>
public class ApplicationRatingEntity : BaseEntity, ITenantEntity
{
    public int CompanyId { get; set; }
    public CompanyEntity? Company { get; set; }

    public int ApplicationId { get; set; }
    public ApplicationEntity? Application { get; set; }

    public int RatedByUserId { get; set; }
    public MarketUserEntity? RatedByUser { get; set; }

    public byte Score { get; set; }

    public static class Constraints
    {
        public const byte MinScore = 1;
        public const byte MaxScore = 5;
    }
}
