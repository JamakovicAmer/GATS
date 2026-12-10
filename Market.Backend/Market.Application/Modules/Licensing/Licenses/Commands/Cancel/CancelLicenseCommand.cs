namespace Market.Application.Modules.Licensing.Licenses.Commands.Cancel;

/// <summary>
/// Cancels the valid license of the active company and refunds the unused days (company owner only).
/// After that the company can choose a new plan.
/// </summary>
public sealed class CancelLicenseCommand : IRequest<CancelLicenseCommandDto>;
