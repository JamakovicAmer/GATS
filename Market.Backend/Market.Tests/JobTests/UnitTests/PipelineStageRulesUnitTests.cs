using Market.Application.Common.Exceptions;
using Market.Application.Modules.Jobs.PipelineStages.Common;
using Market.Domain.Entities.Jobs;

namespace Market.Tests.JobTests.UnitTests;

/// <summary>
/// Order of the pipeline stages: Applied first, custom stages in their order, then Hired and Rejected.
/// </summary>
public class PipelineStageRulesUnitTests
{
    private static PipelineStageEntity Stage(int id, string name, PipelineStageType type, int sortOrder) =>
        new() { Id = id, Name = name, StageType = type, SortOrder = sortOrder };

    [Fact]
    public void Renumber_KeepsSystemStagesAtTheEnds_AndClosesGaps()
    {
        var stages = new List<PipelineStageEntity>
        {
            Stage(1, "Rejected", PipelineStageType.Rejected, 1),
            Stage(2, "Interview", PipelineStageType.Custom, 40),
            Stage(3, "Hired", PipelineStageType.Hired, 2),
            Stage(4, "Applied", PipelineStageType.Applied, 9),
            Stage(5, "Screening", PipelineStageType.Custom, 7)
        };

        PipelineStageRules.Renumber(stages);

        var ordered = stages.OrderBy(s => s.SortOrder).Select(s => s.Name);
        Assert.Equal(["Applied", "Screening", "Interview", "Hired", "Rejected"], ordered);
        Assert.Equal([1, 2, 3, 4, 5], stages.OrderBy(s => s.SortOrder).Select(s => s.SortOrder));
    }

    [Fact]
    public void Renumber_SameSortOrder_UsesIdAsTieBreaker()
    {
        var stages = new List<PipelineStageEntity>
        {
            Stage(1, "Applied", PipelineStageType.Applied, 1),
            Stage(8, "Offer", PipelineStageType.Custom, 2),
            Stage(6, "Interview", PipelineStageType.Custom, 2)
        };

        PipelineStageRules.Renumber(stages);

        Assert.Equal(["Applied", "Interview", "Offer"], stages.OrderBy(s => s.SortOrder).Select(s => s.Name));
    }

    [Fact]
    public void CreateSystemStages_ReturnsAppliedHiredRejectedForTheCompany()
    {
        var stages = PipelineStageEntity.CreateSystemStages(companyId: 7);

        Assert.Equal(
            [PipelineStageType.Applied, PipelineStageType.Hired, PipelineStageType.Rejected],
            stages.OrderBy(s => s.SortOrder).Select(s => s.StageType));
        Assert.All(stages, s => Assert.Equal(7, s.CompanyId));
        Assert.All(stages, s => Assert.True(s.IsSystem));
    }

    [Fact]
    public void EnsureUniqueName_IgnoresLetterCase_AndTheStageItself()
    {
        var post = new JobPostEntity
        {
            Stages = [Stage(1, "Applied", PipelineStageType.Applied, 1), Stage(2, "Interview", PipelineStageType.Custom, 2)]
        };

        Assert.Throws<MarketConflictException>(() => PipelineStageRules.EnsureUniqueName(post, "interview"));
        PipelineStageRules.EnsureUniqueName(post, "Interview", exceptStageId: 2);
        PipelineStageRules.EnsureUniqueName(post, "Offer");
    }
}
