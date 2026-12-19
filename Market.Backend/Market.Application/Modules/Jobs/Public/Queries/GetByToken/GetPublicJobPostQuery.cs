namespace Market.Application.Modules.Jobs.Public.Queries.GetByToken;

/// <summary>Public page of a job post (/jobs/{token}), anonymous.</summary>
public sealed class GetPublicJobPostQuery : IRequest<GetPublicJobPostQueryDto>
{
    public required Guid Token { get; init; }
}
