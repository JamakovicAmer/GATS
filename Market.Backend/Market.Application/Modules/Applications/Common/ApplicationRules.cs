using Market.Domain.Entities.Jobs;

namespace Market.Application.Modules.Applications.Common;

/// <summary>Rules shared by the board and the decision.</summary>
public static class ApplicationRules
{
    /// <summary>Hired and Rejected are final: the application leaves them only by a new decision, never by the board.</summary>
    public static bool IsFinal(PipelineStageEntity? stage) =>
        stage?.StageType is PipelineStageType.Hired or PipelineStageType.Rejected;
}
