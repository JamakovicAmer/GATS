namespace Market.Application.Modules.Applications.Ratings.Commands.Rate;

/// <summary>Sets the current member's rating of an application (Owner, Recruiter); a second call changes it.</summary>
public sealed class RateApplicationCommand : IRequest
{
    [JsonIgnore]
    public int ApplicationId { get; set; }

    public int Score { get; set; }
}
