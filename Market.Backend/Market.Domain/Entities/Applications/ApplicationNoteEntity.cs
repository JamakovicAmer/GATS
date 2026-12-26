using Market.Domain.Common;
using Market.Domain.Entities.Companies;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Applications;

/// <summary>
/// Internal note of a team member on an application. Only members of the company see notes; the applicant never does.
/// The time of the note is <see cref="BaseEntity.CreatedAtUtc"/>.
/// </summary>
public class ApplicationNoteEntity : BaseEntity, ITenantEntity
{
    public int CompanyId { get; set; }
    public CompanyEntity? Company { get; set; }

    public int ApplicationId { get; set; }
    public ApplicationEntity? Application { get; set; }

    public int AuthorUserId { get; set; }
    public MarketUserEntity? AuthorUser { get; set; }

    public string Text { get; set; } = string.Empty;

    public static class Constraints
    {
        public const int TextMaxLength = 2000;
    }
}
