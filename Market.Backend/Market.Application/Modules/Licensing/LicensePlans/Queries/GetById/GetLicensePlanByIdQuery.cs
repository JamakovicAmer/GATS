namespace Market.Application.Modules.Licensing.LicensePlans.Queries.GetById;

public sealed class GetLicensePlanByIdQuery : IRequest<GetLicensePlanByIdQueryDto>
{
    public int Id { get; init; }
}
