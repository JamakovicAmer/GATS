namespace Market.Application.Modules.Licensing.Licenses.Commands.ActivateFree;

public sealed class ActivateFreeLicenseCommandDto
{
    public required int LicenseId { get; init; }
    public required string PlanName { get; init; }
    public required DateTime EndsAtUtc { get; init; }
}
