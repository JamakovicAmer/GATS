using Market.Application.Modules.Licensing.LicensePlans.Common;

namespace Market.Application.Modules.Licensing.LicensePlans.Commands.Create;

/// <summary>Creates a license plan (Admin); returns the new Id.</summary>
public sealed class CreateLicensePlanCommand : LicensePlanCommandBase, IRequest<int>;
