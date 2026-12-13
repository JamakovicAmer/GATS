namespace Market.Domain.Entities.Jobs;

/// <summary>
/// Life cycle of a job post: Draft → Published → Closed → Archived.
/// Only a draft can be deleted; publishing and closing come with the license check (#12, #18).
/// </summary>
public enum JobPostStatus
{
    Draft = 1,
    Published = 2,
    Closed = 3,
    Archived = 4
}
