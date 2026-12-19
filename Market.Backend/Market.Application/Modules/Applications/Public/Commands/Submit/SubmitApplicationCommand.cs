namespace Market.Application.Modules.Applications.Public.Commands.Submit;

/// <summary>
/// Application of a candidate (no account) to a published job post, through its public link.
/// </summary>
public sealed class SubmitApplicationCommand : IRequest<SubmitApplicationCommandDto>
{
    /// <summary>Public token of the job post (from the route).</summary>
    public Guid JobToken { get; set; }

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int CityId { get; set; }
    public string? LinkedInUrl { get; set; }
    public string? PortfolioUrl { get; set; }

    public string CoverLetter { get; set; } = string.Empty;

    public decimal DesiredSalaryMin { get; set; }
    public decimal DesiredSalaryMax { get; set; }
    public int DesiredSalaryCurrencyId { get; set; }

    public DateOnly AvailableFrom { get; set; }

    /// <summary>Consent to the processing of personal data; must be true.</summary>
    public bool GdprConsent { get; set; }

    /// <summary>CV as PDF.</summary>
    public UploadedFile? Cv { get; set; }
}
