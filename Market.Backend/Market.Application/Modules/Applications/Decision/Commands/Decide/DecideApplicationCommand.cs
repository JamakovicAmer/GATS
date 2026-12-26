namespace Market.Application.Modules.Applications.Decision.Commands.Decide;

/// <summary>Final decision on an application.</summary>
public enum ApplicationDecision
{
    Hire = 1,
    Reject = 2
}

/// <summary>
/// Hires or rejects an applicant (Owner or Recruiter): the application moves to the system stage Hired or Rejected,
/// the history gets a row and the applicant gets the email from the company template.
/// The decision comes from the endpoint (hire or reject), not from the request body, so it needs no validator.
/// </summary>
public sealed class DecideApplicationCommand : IRequest<DecideApplicationCommandDto>
{
    public int ApplicationId { get; set; }
    public ApplicationDecision Decision { get; set; }
}

public sealed class DecideApplicationCommandDto
{
    /// <summary>True when this hire filled the last open position and the post was closed (#30).</summary>
    public required bool JobPostClosed { get; init; }
}
