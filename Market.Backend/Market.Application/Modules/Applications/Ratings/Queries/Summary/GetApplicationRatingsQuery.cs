namespace Market.Application.Modules.Applications.Ratings.Queries.Summary;

/// <summary>Average rating of an application and the current member's own score (every member).</summary>
public sealed class GetApplicationRatingsQuery : IRequest<GetApplicationRatingsQueryDto>
{
    public required int ApplicationId { get; init; }
}

public sealed class GetApplicationRatingsQueryDto
{
    /// <summary>Rounded to one decimal; null when nobody rated the application yet.</summary>
    public decimal? Average { get; init; }
    public required int Count { get; init; }

    /// <summary>Score of the current member, null if they have not rated.</summary>
    public int? MyScore { get; init; }
}
