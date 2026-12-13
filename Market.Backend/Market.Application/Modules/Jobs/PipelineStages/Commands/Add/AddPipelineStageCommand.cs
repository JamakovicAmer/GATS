namespace Market.Application.Modules.Jobs.PipelineStages.Commands.Add;

/// <summary>Adds a custom stage before Hired and Rejected (Owner or Recruiter). Returns its Id.</summary>
public sealed class AddPipelineStageCommand : IRequest<int>
{
    [JsonIgnore]
    public int JobPostId { get; set; }

    public string Name { get; set; } = string.Empty;
}
