using Market.Domain.Entities.Jobs;

namespace Market.Application.Modules.Jobs.JobPosts.Commands.Delete;

public sealed class DeleteJobPostCommandHandler(IAppDbContext ctx, ICurrentTenantService tenant)
    : IRequestHandler<DeleteJobPostCommand>
{
    public async Task Handle(DeleteJobPostCommand request, CancellationToken ct)
    {
        await tenant.RequireMembershipAsync(ct, CompanyRole.Owner, CompanyRole.Recruiter);

        var post = await ctx.JobPosts.FirstOrDefaultAsync(p => p.Id == request.Id, ct)
            ?? throw new MarketNotFoundException($"Oglas (ID={request.Id}) nije pronađen.");

        if (post.Status != JobPostStatus.Draft)
            throw new MarketConflictException("Samo nacrt oglasa se može obrisati; objavljen oglas se zatvara.");

        // soft delete (see DatabaseContext)
        ctx.JobPosts.Remove(post);
        await ctx.SaveChangesAsync(ct);
    }
}
