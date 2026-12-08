using Market.Application.Modules.Licensing.LicensePlans.Common;

namespace Market.Application.Modules.Licensing.LicensePlans.Commands.Update;

/// <summary>
/// Updates a plan (Admin). Licenses that were already bought keep the price and limits they were bought with.
/// </summary>
public sealed class UpdateLicensePlanCommand : LicensePlanCommandBase, IRequest
{
    [JsonIgnore]
    public int Id { get; set; }
}
