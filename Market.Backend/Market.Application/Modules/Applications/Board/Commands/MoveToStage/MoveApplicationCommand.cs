namespace Market.Application.Modules.Applications.Board.Commands.MoveToStage;

/// <summary>
/// Moves an application to another stage of its job post (drag and drop on the board; Owner or Recruiter).
/// Hired and Rejected are final decisions with their own confirmed action (#29), so they are not drop targets.
/// </summary>
public sealed class MoveApplicationCommand : IRequest
{
    [JsonIgnore]
    public int ApplicationId { get; set; }

    public int StageId { get; set; }
}
