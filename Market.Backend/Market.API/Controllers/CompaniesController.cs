using Market.Application.Modules.Companies.Commands.Register;
using Market.Shared.Dtos;

namespace Market.API.Controllers;

/// <summary>
/// Companies (tenants) that publish job posts.
/// </summary>
[ApiController]
[Route("[controller]")]
public class CompaniesController(ISender sender) : ControllerBase
{
    /// <summary>
    /// Registers a company together with its owner account and logs the owner in
    /// (201 + tokens, same shape as login, plus the new company's Id and slug).
    /// Unknown industry or city → 404; an email that is already registered → 409.
    /// </summary>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RegisterCompanyCommandDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RegisterCompanyCommandDto>> Register(RegisterCompanyCommand command, CancellationToken ct)
    {
        var result = await sender.Send(command, ct);

        // There is no "get company" endpoint yet, so the response has no Location header.
        return StatusCode(StatusCodes.Status201Created, result);
    }
}
