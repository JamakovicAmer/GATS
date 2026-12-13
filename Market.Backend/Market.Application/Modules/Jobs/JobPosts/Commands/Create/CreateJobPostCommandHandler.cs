using Market.Application.Modules.Jobs.JobPosts.Common;
using Market.Domain.Entities.Jobs;

namespace Market.Application.Modules.Jobs.JobPosts.Commands.Create;

public sealed class CreateJobPostCommandHandler(IAppDbContext ctx, ICurrentTenantService tenant)
    : IRequestHandler<CreateJobPostCommand, int>
{
    public async Task<int> Handle(CreateJobPostCommand request, CancellationToken ct)
    {
        var membership = await tenant.RequireMembershipAsync(ct, CompanyRole.Owner, CompanyRole.Recruiter);
        await JobPostRules.EnsureReferencesExistAsync(ctx, request, ct);

        // CompanyId is set by the tenant interceptor from the active company
        var post = new JobPostEntity
        {
            Status = JobPostStatus.Draft,
            PublicToken = Guid.NewGuid(),
            CreatedByUserId = membership.UserId
        };
        JobPostRules.Apply(post, request);
        // Applied, Hired and Rejected; CompanyId 0 is filled in by the interceptor like for the post
        post.Stages = PipelineStageEntity.CreateSystemStages(companyId: 0);

        ctx.JobPosts.Add(post);
        await ctx.SaveChangesAsync(ct);

        return post.Id;
    }
}
