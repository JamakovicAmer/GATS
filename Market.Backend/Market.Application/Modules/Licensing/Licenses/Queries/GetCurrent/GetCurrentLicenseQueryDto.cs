namespace Market.Application.Modules.Licensing.Licenses.Queries.GetCurrent;

public sealed class GetCurrentLicenseQueryDto
{
    /// <summary>Null = the company has no valid license and cannot publish job posts.</summary>
    public CurrentLicenseDto? License { get; init; }

    /// <summary>The company already had the free plan (it can be activated only once).</summary>
    public required bool FreePlanUsed { get; init; }
}

public sealed class CurrentLicenseDto
{
    public required int Id { get; init; }
    public required int LicensePlanId { get; init; }
    public required string PlanName { get; init; }
    public required bool IsFree { get; init; }

    /// <summary>Null = unlimited.</summary>
    public int? MaxActiveJobPosts { get; init; }

    public required DateTime StartsAtUtc { get; init; }
    public required DateTime EndsAtUtc { get; init; }

    /// <summary>Whole days left, rounded up (a license that ends in 3 hours has 1 day left).</summary>
    public required int DaysLeft { get; init; }

    /// <summary>What was paid (null for a free license).</summary>
    public decimal? PaidAmount { get; init; }
    public string? PaidCurrency { get; init; }
}
