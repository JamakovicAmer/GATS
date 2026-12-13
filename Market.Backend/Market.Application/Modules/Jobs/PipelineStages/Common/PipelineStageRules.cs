using Market.Domain.Entities.Jobs;

namespace Market.Application.Modules.Jobs.PipelineStages.Common;

/// <summary>
/// Shared rules for changing the stages of a job post.
/// </summary>
public static class PipelineStageRules
{
    /// <summary>
    /// The post of the active company with its stages (deleted stages are left out by the soft delete filter).
    /// Unknown post → 404; closed or archived post → 409 (its pipeline is final).
    /// </summary>
    public static async Task<JobPostEntity> LoadEditablePostAsync(IAppDbContext ctx, int jobPostId, CancellationToken ct)
    {
        var post = await ctx.JobPosts
            .Include(p => p.Stages)
            .FirstOrDefaultAsync(p => p.Id == jobPostId, ct)
            ?? throw new MarketNotFoundException($"Oglas (ID={jobPostId}) nije pronađen.");

        if (post.Status is JobPostStatus.Closed or JobPostStatus.Archived)
            throw new MarketConflictException("Faze zatvorenog ili arhiviranog oglasa se ne mogu mijenjati.");

        return post;
    }

    /// <summary>A custom stage of the post; unknown → 404, system stage → 409.</summary>
    public static PipelineStageEntity GetCustomStage(JobPostEntity post, int stageId)
    {
        var stage = post.Stages.FirstOrDefault(s => s.Id == stageId)
            ?? throw new MarketNotFoundException($"Faza (ID={stageId}) nije pronađena.");

        if (stage.IsSystem)
            throw new MarketConflictException("Sistemske faze (Prijavljen, Zaposlen, Odbijen) se ne mogu mijenjati ni brisati.");

        return stage;
    }

    /// <summary>Names are unique within a post, without regard to letter case → 409.</summary>
    public static void EnsureUniqueName(JobPostEntity post, string name, int? exceptStageId = null)
    {
        var taken = post.Stages.Any(s =>
            s.Id != exceptStageId && string.Equals(s.Name.Trim(), name, StringComparison.OrdinalIgnoreCase));

        if (taken)
            throw new MarketConflictException($"Faza \"{name}\" već postoji na ovom oglasu.");
    }

    /// <summary>
    /// Sets SortOrder 1..n: Applied, the custom stages in their current order, Hired, Rejected.
    /// The system stages therefore always stay at the start and at the end of the board.
    /// </summary>
    public static void Renumber(IEnumerable<PipelineStageEntity> stages)
    {
        var ordered = stages
            .OrderBy(s => s.StageType switch
            {
                PipelineStageType.Applied => 0,
                PipelineStageType.Custom => 1,
                PipelineStageType.Hired => 2,
                _ => 3
            })
            .ThenBy(s => s.SortOrder)
            .ThenBy(s => s.Id)
            .ToList();

        for (var i = 0; i < ordered.Count; i++)
            ordered[i].SortOrder = i + 1;
    }
}
