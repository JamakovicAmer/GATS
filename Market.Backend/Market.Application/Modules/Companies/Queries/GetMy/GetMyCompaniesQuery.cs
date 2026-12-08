namespace Market.Application.Modules.Companies.Queries.GetMy;

/// <summary>
/// Companies in which the current user is an active member (for the company switcher).
/// </summary>
public sealed class GetMyCompaniesQuery : IRequest<List<GetMyCompaniesQueryDto>>;
