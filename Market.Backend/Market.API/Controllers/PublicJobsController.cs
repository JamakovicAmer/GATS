using Market.Application.Modules.Jobs.Public.Queries.GetByToken;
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
    /// <summary>A job post by its public token. Unknown or no longer open → 404.</summary>
    [HttpGet("{token:guid}")]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    public async Task<GetPublicJobPostQueryDto> GetByToken(Guid token, CancellationToken ct)
    {
        return await sender.Send(new GetPublicJobPostQuery { Token = token }, ct);
    }
}
