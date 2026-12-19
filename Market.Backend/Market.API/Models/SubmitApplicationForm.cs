namespace Market.API.Models;

/// <summary>
/// multipart/form-data body of POST /public/jobs/{token}/apply: the fields of the application and the CV file.
/// The controller maps it to SubmitApplicationCommand, so the Application layer does not depend on IFormFile.
/// Text fields are nullable on purpose: an empty field must reach FluentValidation, which returns every error
/// at once, instead of the automatic [Required] check of nullable reference types that stops at the binding step.
/// </summary>
public sealed class SubmitApplicationForm
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public int CityId { get; set; }
    public string? LinkedInUrl { get; set; }
    public string? PortfolioUrl { get; set; }
    public string? CoverLetter { get; set; }
    public decimal DesiredSalaryMin { get; set; }
    public decimal DesiredSalaryMax { get; set; }
    public int DesiredSalaryCurrencyId { get; set; }
    /// <summary>yyyy-MM-dd</summary>
    public DateOnly AvailableFrom { get; set; }
    public bool GdprConsent { get; set; }
    public IFormFile? Cv { get; set; }
}
