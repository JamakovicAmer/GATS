using Market.API.Models;
using Market.Application.Common;
using Market.Application.Modules.Applications.Public.Commands.Submit;
using Market.Application.Modules.Jobs.Public.Queries.GetByToken;
using Market.Application.Modules.Jobs.Public.Queries.Search;
using Market.Shared.Dtos;

namespace Market.API.Controllers;

/// <summary>
/// Public job pages for candidates (no account). Only published posts of active companies with a valid
/// license are shown, and only while the application deadline has not passed.
/// </summary>
[ApiController]
[Route("public/jobs")]
[AllowAnonymous]
public class PublicJobsController(ISender sender) : ControllerBase
{
    /// <summary>
    /// Open job posts of all companies, newest first. Filters: search (title), cityId, employmentTypeId,
    /// company (part of the name), minSalary (in KM, compared after conversion).
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    public async Task<PageResult<SearchPublicJobPostsQueryDto>> Search([FromQuery] SearchPublicJobPostsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    /// <summary>A job post by its public token. Unknown or no longer open → 404.</summary>
    [HttpGet("{token:guid}")]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    public async Task<GetPublicJobPostQueryDto> GetByToken(Guid token, CancellationToken ct)
    {
        return await sender.Send(new GetPublicJobPostQuery { Token = token }, ct);
    }

    /// <summary>Upper limit of the whole request: the CV (at most 5 MB) and the text fields.</summary>
    private const long MaxApplicationRequestBytes = 6 * 1024 * 1024;

    /// <summary>
    /// Application of a candidate (multipart/form-data with the CV as PDF). Validation errors → 400,
    /// post not open → 404, the same email already applied to this post → 409.
    /// </summary>
    [HttpPost("{token:guid}/apply")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxApplicationRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxApplicationRequestBytes)]
    [ProducesResponseType(typeof(SubmitApplicationCommandDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SubmitApplicationCommandDto>> Apply(Guid token, [FromForm] SubmitApplicationForm form, CancellationToken ct)
    {
        await using var cvStream = form.Cv?.OpenReadStream();

        var result = await sender.Send(new SubmitApplicationCommand
        {
            JobToken = token,
            FirstName = form.FirstName ?? string.Empty,
            LastName = form.LastName ?? string.Empty,
            Email = form.Email ?? string.Empty,
            Phone = form.Phone ?? string.Empty,
            CityId = form.CityId,
            LinkedInUrl = form.LinkedInUrl,
            PortfolioUrl = form.PortfolioUrl,
            CoverLetter = form.CoverLetter ?? string.Empty,
            DesiredSalaryMin = form.DesiredSalaryMin,
            DesiredSalaryMax = form.DesiredSalaryMax,
            DesiredSalaryCurrencyId = form.DesiredSalaryCurrencyId,
            AvailableFrom = form.AvailableFrom,
            GdprConsent = form.GdprConsent,
            Cv = form.Cv is null ? null : new UploadedFile(form.Cv.FileName, form.Cv.ContentType, form.Cv.Length, cvStream!)
        }, ct);

        return StatusCode(StatusCodes.Status201Created, result);
    }
}
