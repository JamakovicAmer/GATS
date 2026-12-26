using Market.Domain.Entities.Applications;

namespace Market.Application.Modules.Applications.Notes.Commands.Add;

public sealed class AddApplicationNoteCommandHandler(IAppDbContext ctx, ICurrentTenantService tenant)
    : IRequestHandler<AddApplicationNoteCommand, int>
{
    public async Task<int> Handle(AddApplicationNoteCommand request, CancellationToken ct)
    {
        var membership = await tenant.RequireMembershipAsync(ct, CompanyRole.Owner, CompanyRole.Recruiter);

        // the tenant filter hides applications of other companies (404)
        var exists = await ctx.Applications.AnyAsync(a => a.Id == request.ApplicationId, ct);
        if (!exists)
            throw new MarketNotFoundException($"Prijava (ID={request.ApplicationId}) nije pronađena.");

        var note = new ApplicationNoteEntity
        {
            CompanyId = membership.CompanyId,
            ApplicationId = request.ApplicationId,
            AuthorUserId = membership.UserId,
            Text = request.Text.Trim()
        };

        ctx.ApplicationNotes.Add(note);
        await ctx.SaveChangesAsync(ct);
        return note.Id;
    }
}
