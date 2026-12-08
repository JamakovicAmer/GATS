namespace Market.Application.Modules.Licensing.LicensePlans.Commands.Delete;

/// <summary>
/// Deletes a plan (soft delete, Admin). To stop selling a plan but keep it visible in history, deactivate it instead.
/// </summary>
public sealed class DeleteLicensePlanCommand : IRequest
{
    public int Id { get; init; }
}
