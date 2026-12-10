namespace Market.Application.Modules.Licensing.Licenses.Commands.ActivateFree;

/// <summary>
/// Activates the free (trial) plan for the active company: no payment, only once per company (company owner only).
/// </summary>
public sealed class ActivateFreeLicenseCommand : IRequest<ActivateFreeLicenseCommandDto>;
