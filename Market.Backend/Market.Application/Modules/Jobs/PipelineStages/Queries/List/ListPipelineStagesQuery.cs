namespace Market.Application.Modules.Jobs.PipelineStages.Queries.List;

/// <summary>Stages of a job post in board order (every member of the company).</summary>
public sealed class ListPipelineStagesQuery : IRequest<List<ListPipelineStagesQueryDto>>
{
    public int JobPostId { get; set; }
}
