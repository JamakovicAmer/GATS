using Market.Application.Modules.Companies.Dashboard.Queries.Get;
using Market.Application.Modules.Companies.Settings.Commands.Update;
using Market.Application.Modules.Companies.Settings.Queries.Get;
using Market.Application.Modules.Auth.Commands.Login;
using Market.Application.Modules.Companies.Commands.Register;
using Market.Application.Modules.Companies.Commands.Switch;
using Market.Application.Modules.Companies.Commands.UpdateCurrent;
using Market.Application.Modules.Companies.Queries.GetCurrent;
using Market.Application.Modules.Companies.Queries.GetMy;
using Market.Shared.Constants;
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

        // The new company is the owner's active company: GET /Companies/current
        return CreatedAtAction(nameof(GetCurrent), null, result);
    }

    /// <summary>
    /// Companies in which the current user is an active member (company switcher).
    /// </summary>
    [HttpGet("my")]
    public async Task<List<GetMyCompaniesQueryDto>> GetMy(CancellationToken ct)
    {
        return await sender.Send(new GetMyCompaniesQuery(), ct);
    }

    /// <summary>
    /// Makes another of the user's companies active and returns new tokens (same shape as login).
    /// The presented refresh token is revoked. A company the user is not a member of → 404.
    /// </summary>
    [HttpPost("switch")]
    [ProducesResponseType(typeof(LoginCommandDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    public async Task<LoginCommandDto> Switch(SwitchCompanyCommand command, CancellationToken ct)
    {
        return await sender.Send(command, ct);
    }

    /// <summary>
    /// Data of the active company and the user's role in it. Any active member.
    /// </summary>
    [HttpGet("current")]
    [Authorize(Policy = PolicyNames.CompanyMember)]
    [ProducesResponseType(typeof(GetCurrentCompanyQueryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status403Forbidden)]
    public async Task<GetCurrentCompanyQueryDto> GetCurrent(CancellationToken ct)
    {
        return await sender.Send(new GetCurrentCompanyQuery(), ct);
    }

    /// <summary>
    /// Updates the active company (Owner only; Recruiter and Viewer → 403). The slug does not change.
    /// </summary>
    [HttpPut("current")]
    [Authorize(Policy = PolicyNames.CompanyOwner)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    public async Task UpdateCurrent(UpdateCurrentCompanyCommand command, CancellationToken ct)
    {
        await sender.Send(command, ct);
    }

    /// <summary>Settings of the active company: default currency and candidate email templates. Any active member.</summary>
    [HttpGet("settings")]
    [Authorize(Policy = PolicyNames.CompanyMember)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status403Forbidden)]
    public async Task<GetCompanySettingsQueryDto> GetSettings(CancellationToken ct)
    {
        return await sender.Send(new GetCompanySettingsQuery(), ct);
    }

    /// <summary>Saves the settings of the active company (Owner only).</summary>
    [HttpPut("settings")]
    [Authorize(Policy = PolicyNames.CompanyOwner)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    public async Task UpdateSettings(UpdateCompanySettingsCommand command, CancellationToken ct)
    {
        await sender.Send(command, ct);
    }

    /// <summary>Dashboard of the active company: open posts, applications per stage, time to hire, license. Any active member.</summary>
    [HttpGet("dashboard")]
    [Authorize(Policy = PolicyNames.CompanyMember)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status403Forbidden)]
    public async Task<GetCompanyDashboardQueryDto> GetDashboard(CancellationToken ct)
    {
        return await sender.Send(new GetCompanyDashboardQuery(), ct);
    }
}
