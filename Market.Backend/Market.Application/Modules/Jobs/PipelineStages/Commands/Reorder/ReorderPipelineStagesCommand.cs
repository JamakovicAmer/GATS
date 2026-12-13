namespace Market.Application.Modules.Jobs.PipelineStages.Commands.Reorder;

/// <summary>
/// New order of the custom stages (Owner or Recruiter). The list must contain every custom stage of the post
/// exactly once; the system stages keep their places.
/// </summary>
public sealed class ReorderPipelineStagesCommand : IRequest
{
    [JsonIgnore]
    public int JobPostId { get; set; }

    public List<int> StageIds { get; set; } = [];
}
