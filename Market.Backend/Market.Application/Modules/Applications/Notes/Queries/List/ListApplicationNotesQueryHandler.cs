namespace Market.Application.Modules.Applications.Notes.Queries.List;

public sealed class ListApplicationNotesQueryHandler(IAppDbContext ctx, ICurrentTenantService tenant)
    : IRequestHandler<ListApplicationNotesQuery, List<ListApplicationNotesQueryDto>>
{
    public async Task<List<ListApplicationNotesQueryDto>> Handle(ListApplicationNotesQuery request, CancellationToken ct)
    {
        var membership = await tenant.RequireMembershipAsync(ct);

        var exists = await ctx.Applications.AnyAsync(a => a.Id == request.ApplicationId, ct);
        if (!exists)
            throw new MarketNotFoundException($"Prijava (ID={request.ApplicationId}) nije pronađena.");

        var userId = membership.UserId;
        var isOwner = membership.Role == CompanyRole.Owner;
        var isViewer = membership.Role == CompanyRole.Viewer;

        return await ctx.ApplicationNotes
            .AsNoTracking()
            .Where(n => n.ApplicationId == request.ApplicationId)
            .OrderByDescending(n => n.CreatedAtUtc)
            .ThenByDescending(n => n.Id)
            .Select(n => new ListApplicationNotesQueryDto
            {
                Id = n.Id,
                Text = n.Text,
                AuthorName = n.AuthorUser!.Firstname + " " + n.AuthorUser.Lastname,
                CreatedAtUtc = n.CreatedAtUtc,
                CanDelete = !isViewer && (isOwner || n.AuthorUserId == userId)
            })
            .ToListAsync(ct);
    }
}
