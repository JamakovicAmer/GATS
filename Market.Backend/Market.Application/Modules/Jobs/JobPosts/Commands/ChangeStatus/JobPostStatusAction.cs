namespace Market.Application.Modules.Jobs.JobPosts.Commands.ChangeStatus;

/// <summary>Step in the life of a job post. Allowed steps: Draft → Published → Closed → Archived.</summary>
public enum JobPostStatusAction
{
    /// <summary>Draft → Published: applications open through the public link.</summary>
    Publish = 1,

    /// <summary>Published → Closed: no new applications; the existing ones stay on the board.</summary>
    Close = 2,

    /// <summary>Closed → Archived: hidden from the default list, kept for history.</summary>
    Archive = 3
}
