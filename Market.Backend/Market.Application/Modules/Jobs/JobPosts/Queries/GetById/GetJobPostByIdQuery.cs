namespace Market.Application.Modules.Jobs.JobPosts.Queries.GetById;

/// <summary>One job post of the active company (every member).</summary>
public sealed class GetJobPostByIdQuery : IRequest<GetJobPostByIdQueryDto>
{
    public required int Id { get; init; }
}
