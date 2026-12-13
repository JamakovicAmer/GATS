namespace Market.Application.Modules.Jobs.PipelineStages.Commands.Rename;

/// <summary>Renames a custom stage (Owner or Recruiter). System stages → 409.</summary>
public sealed class RenamePipelineStageCommand : IRequest
{
    [JsonIgnore]
    public int JobPostId { get; set; }

    [JsonIgnore]
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
}
