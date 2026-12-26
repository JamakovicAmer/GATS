using Market.Domain.Entities.Jobs;

namespace Market.Application.Modules.Applications.Common;

/// <summary>Rules shared by the board and the decision.</summary>
public static class ApplicationRules
{
    /// <summary>Hired and Rejected are final: the application leaves them only by a new decision, never by the board.</summary>
    public static bool IsFinal(PipelineStageEntity? stage) =>
        stage?.StageType is PipelineStageType.Hired or PipelineStageType.Rejected;

    /// <summary>
    /// True when one more hire fills all open positions of the post.
    /// <paramref name="hiredBefore"/> counts the applications already in Hired, without the current one.
    /// </summary>
    public static bool FillsAllPositions(int hiredBefore, int openPositions) => hiredBefore + 1 >= openPositions;
}
