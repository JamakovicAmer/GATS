using Market.Application.Modules.Jobs.JobPosts.Common;
using Market.Domain.Entities.Jobs;

namespace Market.Application.Modules.Jobs.JobPosts.Commands.Update;

public sealed class UpdateJobPostCommandHandler(IAppDbContext ctx, ICurrentTenantService tenant)
    : IRequestHandler<UpdateJobPostCommand>
{
    public async Task Handle(UpdateJobPostCommand request, CancellationToken ct)
    {
        await tenant.RequireMembershipAsync(ct, CompanyRole.Owner, CompanyRole.Recruiter);

        // the tenant filter: a post of another company is "not found", not "forbidden"
        var post = await ctx.JobPosts.FirstOrDefaultAsync(p => p.Id == request.Id, ct)
            ?? throw new MarketNotFoundException($"Oglas (ID={request.Id}) nije pronađen.");

        if (post.Status is JobPostStatus.Closed or JobPostStatus.Archived)
            throw new MarketConflictException("Zatvoren ili arhiviran oglas se ne može mijenjati.");

        await JobPostRules.EnsureReferencesExistAsync(ctx, request, ct);

        JobPostRules.Apply(post, request);
        await ctx.SaveChangesAsync(ct);
    }
}
