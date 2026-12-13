namespace Market.Domain.Entities.Jobs;

/// <summary>
/// Kind of a pipeline stage. Every job post has the three system stages; the company adds custom ones between them.
/// Stored as int.
/// </summary>
public enum PipelineStageType
{
    /// <summary>Defined by the company; can be renamed, moved and deleted.</summary>
    Custom = 1,

    /// <summary>First stage: every new application starts here.</summary>
    Applied = 2,

    /// <summary>Final stage for applicants who got the job.</summary>
    Hired = 3,

    /// <summary>Final stage for rejected applicants.</summary>
    Rejected = 4
}
