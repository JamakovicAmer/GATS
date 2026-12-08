namespace Market.Shared.Constants;

/// <summary>
/// Names of the authorization policies registered in Market.API (see <c>AddAuthorization</c>).
/// Use them with <c>[Authorize(Policy = PolicyNames.Admin)]</c> instead of repeating string literals.
/// </summary>
public static class PolicyNames
{
    /// <summary>
    /// Only users whose access token contains the claim <c>is_admin = "true"</c>.
    /// </summary>
    public const string Admin = "Admin";

    /// <summary>
    /// Any active member (Owner, Recruiter or Viewer) of the active company.
    /// The membership is checked in the database on every request, not only in the token.
    /// </summary>
    public const string CompanyMember = "CompanyMember";

    /// <summary>
    /// Owner or Recruiter of the active company: members who work with job posts and applications.
    /// </summary>
    public const string CompanyRecruiter = "CompanyRecruiter";

    /// <summary>
    /// Only the Owner of the active company: company data, team and licenses.
    /// </summary>
    public const string CompanyOwner = "CompanyOwner";
}
