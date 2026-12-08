using Market.Application.Modules.Licensing.LicensePlans.Commands.Create;
using Market.Application.Modules.Licensing.LicensePlans.Commands.Delete;
using Market.Application.Modules.Licensing.LicensePlans.Commands.Update;
using Market.Application.Modules.Licensing.LicensePlans.Queries.GetById;
using Market.Application.Modules.Licensing.LicensePlans.Queries.List;
using Market.Shared.Constants;
using Market.Shared.Dtos;

namespace Market.API.Controllers;

/// <summary>
/// Administration of license plans (platform administrator only).
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorize(Policy = PolicyNames.Admin)]
public class LicensePlansController(ISender sender) : ControllerBase
{
    /// <summary>Plans with paging and filters (search, isActive, isFree), ordered by SortOrder.</summary>
    [HttpGet]
    public async Task<PageResult<ListLicensePlansQueryDto>> List([FromQuery] ListLicensePlansQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    public async Task<GetLicensePlanByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        return await sender.Send(new GetLicensePlanByIdQuery { Id = id }, ct);
    }

    /// <summary>
    /// Creates a plan. Unknown currency → 404; taken name or a second free plan → 409.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
    public async Task<ActionResult> Create(CreateLicensePlanCommand command, CancellationToken ct)
    {
        var id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
    public async Task Update(int id, UpdateLicensePlanCommand command, CancellationToken ct)
    {
        // Id from the route takes precedence
        command.Id = id;
        await sender.Send(command, ct);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteLicensePlanCommand { Id = id }, ct);
    }
}
