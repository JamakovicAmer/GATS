namespace Market.Application.Modules.Licensing.Licenses.Queries.GetCurrent;

/// <summary>The valid license of the active company (null when there is none).</summary>
public sealed class GetCurrentLicenseQuery : IRequest<GetCurrentLicenseQueryDto>;
