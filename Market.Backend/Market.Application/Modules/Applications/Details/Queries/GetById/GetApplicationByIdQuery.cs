namespace Market.Application.Modules.Applications.Details.Queries.GetById;

/// <summary>One application with the applicant's data (every member of the company).</summary>
public sealed class GetApplicationByIdQuery : IRequest<GetApplicationByIdQueryDto>
{
    public required int Id { get; init; }
}
