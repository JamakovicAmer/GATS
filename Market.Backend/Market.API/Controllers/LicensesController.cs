using Market.Application.Modules.Licensing.Licenses.Commands.ActivateFree;
using Market.Application.Modules.Licensing.Licenses.Commands.Cancel;
using Market.Application.Modules.Licensing.Licenses.Commands.Purchase;
using Market.Application.Modules.Licensing.Licenses.Queries.GetCurrent;
using Market.Application.Modules.Licensing.Licenses.Queries.ListOffers;
using Market.Application.Modules.Licensing.Licenses.Queries.ListPayments;
using Market.Application.Modules.Licensing.Licenses.Queries.RefundPreview;
using Market.Shared.Constants;
using Market.Shared.Dtos;

namespace Market.API.Controllers;

/// <summary>
/// Licenses of the active company: plan offers, purchase, cancellation and payment history.
/// Every member can see the current license; only the company owner manages licenses.
/// (Policies on the class and on an action are combined: both must pass.)
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorize(Policy = PolicyNames.CompanyMember)]
public class LicensesController(ISender sender) : ControllerBase
{
    /// <summary>
    /// Active plans with prices in the chosen currency (BAM, EUR or USD), at the rate valid now.
    /// A currency without a rate → 409.
    /// </summary>
    [HttpGet("offers")]
    [Authorize(Policy = PolicyNames.CompanyOwner)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
    public async Task<ListLicenseOffersQueryDto> Offers([FromQuery] ListLicenseOffersQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    /// <summary>
    /// The valid license of the active company (license = null when there is none). Every member can see it.
    /// </summary>
    [HttpGet("current")]
    public async Task<GetCurrentLicenseQueryDto> Current(CancellationToken ct)
    {
        return await sender.Send(new GetCurrentLicenseQuery(), ct);
    }

    /// <summary>
    /// Buys a paid plan with a simulated payment. Stores the payment currency, amount, applied rates
    /// and the amount in KM. Already a valid license, a free plan or a changed price → 409.
    /// </summary>
    [HttpPost("purchase")]
    [Authorize(Policy = PolicyNames.CompanyOwner)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PurchaseLicenseCommandDto>> Purchase(PurchaseLicenseCommand command, CancellationToken ct)
    {
        var result = await sender.Send(command, ct);
        return CreatedAtAction(nameof(Current), null, result);
    }

    /// <summary>
    /// Activates the free (trial) plan without payment, once per company.
    /// Already used, or a valid license exists → 409.
    /// </summary>
    [HttpPost("activate-free")]
    [Authorize(Policy = PolicyNames.CompanyOwner)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ActivateFreeLicenseCommandDto>> ActivateFree(CancellationToken ct)
    {
        var result = await sender.Send(new ActivateFreeLicenseCommand(), ct);
        return CreatedAtAction(nameof(Current), null, result);
    }

    /// <summary>
    /// What the company would get back if it cancelled the current license now. No valid license → 404.
    /// </summary>
    [HttpGet("current/refund-preview")]
    [Authorize(Policy = PolicyNames.CompanyOwner)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    public async Task<GetRefundPreviewQueryDto> RefundPreview(CancellationToken ct)
    {
        return await sender.Send(new GetRefundPreviewQuery(), ct);
    }

    /// <summary>
    /// Cancels the current license and refunds the unused whole days in the original payment currency.
    /// No valid license → 404.
    /// </summary>
    [HttpPost("current/cancel")]
    [Authorize(Policy = PolicyNames.CompanyOwner)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    public async Task<CancelLicenseCommandDto> Cancel(CancellationToken ct)
    {
        return await sender.Send(new CancelLicenseCommand(), ct);
    }

    /// <summary>
    /// Payments and refunds of the active company with paging and filters
    /// (search, type, currency, fromUtc, toUtc), newest first.
    /// </summary>
    [HttpGet("payments")]
    [Authorize(Policy = PolicyNames.CompanyOwner)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    public async Task<PageResult<ListPaymentTransactionsQueryDto>> Payments(
        [FromQuery] ListPaymentTransactionsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }
}
