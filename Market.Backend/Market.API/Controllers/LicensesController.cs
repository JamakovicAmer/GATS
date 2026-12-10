using Market.Application.Modules.Licensing.Licenses.Queries.ListOffers;
using Market.Shared.Constants;
using Market.Shared.Dtos;

namespace Market.API.Controllers;

/// <summary>
/// Licenses of the active company: plan offers, purchase, cancellation and payment history.
/// Only the company owner manages licenses.
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorize(Policy = PolicyNames.CompanyOwner)]
public class LicensesController(ISender sender) : ControllerBase
{
    /// <summary>
    /// Active plans with prices in the chosen currency (BAM, EUR or USD), at the rate valid now.
    /// A currency without a rate → 409.
    /// </summary>
    [HttpGet("offers")]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
    public async Task<ListLicenseOffersQueryDto> Offers([FromQuery] ListLicenseOffersQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }
}
