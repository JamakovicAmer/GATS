namespace Market.Shared.Constants;

/// <summary>
/// Names of the application's own claims in the access token (the frontend reads the same names).
/// </summary>
public static class AppClaimTypes
{
    /// <summary>Id of the active company, e.g. "3". Missing for users without a company.</summary>
    public const string CompanyId = "company_id";

    /// <summary>Role in the active company: "Owner", "Recruiter" or "Viewer".</summary>
    public const string CompanyRole = "company_role";
}
