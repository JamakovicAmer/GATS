namespace Market.Application.Modules.Jobs.PipelineStages.Commands.Delete;

/// <summary>Deletes a custom stage (Owner or Recruiter). System stages → 409.</summary>
public sealed class DeletePipelineStageCommand : IRequest
{
    public int JobPostId { get; set; }
    public int Id { get; set; }
}
