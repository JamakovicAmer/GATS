namespace Market.Domain.Entities.Companies;

/// <summary>
/// Role of a user inside one company. The same user can have different roles in different companies.
/// Stored as int; the values must not change once data exists.
/// </summary>
public enum CompanyRole
{
    /// <summary>Manages the company profile, team, licenses and everything a recruiter can do.</summary>
    Owner = 1,

    /// <summary>Manages job posts and applications.</summary>
    Recruiter = 2,

    /// <summary>Read-only access to job posts and applications.</summary>
    Viewer = 3
}
