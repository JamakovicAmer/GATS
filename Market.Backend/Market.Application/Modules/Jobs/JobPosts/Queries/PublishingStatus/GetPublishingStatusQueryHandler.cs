using Market.Application.Modules.Jobs.JobPosts.Common;

namespace Market.Application.Modules.Jobs.JobPosts.Queries.PublishingStatus;

public sealed class GetPublishingStatusQueryHandler(IAppDbContext ctx, ICurrentTenantService tenant, TimeProvider time)
    : IRequestHandler<GetPublishingStatusQuery, GetPublishingStatusQueryDto>
{
    public async Task<GetPublishingStatusQueryDto> Handle(GetPublishingStatusQuery request, CancellationToken ct)
    {
        await tenant.RequireMembershipAsync(ct);

        var state = await JobPublishingRules.GetStateAsync(ctx, time.GetUtcNow().UtcDateTime, ct);

        return new GetPublishingStatusQueryDto
        {
            HasValidLicense = state.HasValidLicense,
            PlanName = state.PlanName,
            LicenseEndsAtUtc = state.LicenseEndsAtUtc,
            MaxActiveJobPosts = state.MaxActiveJobPosts,
            PublishedCount = state.PublishedCount,
            CanPublish = state.CanPublish
        };
    }
}
