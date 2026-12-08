using Market.Application.Modules.Licensing.LicensePlans.Common;

namespace Market.Application.Modules.Licensing.LicensePlans.Commands.Update;

public sealed class UpdateLicensePlanCommandValidator : LicensePlanCommandValidator<UpdateLicensePlanCommand>
{
    public UpdateLicensePlanCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("Id mora biti pozitivan broj.");
    }
}
