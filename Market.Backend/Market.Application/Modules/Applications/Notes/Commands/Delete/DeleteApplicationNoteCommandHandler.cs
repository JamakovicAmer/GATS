namespace Market.Application.Modules.Applications.Notes.Commands.Delete;

public sealed class DeleteApplicationNoteCommandHandler(IAppDbContext ctx, ICurrentTenantService tenant)
    : IRequestHandler<DeleteApplicationNoteCommand>
{
    public async Task Handle(DeleteApplicationNoteCommand request, CancellationToken ct)
    {
        var membership = await tenant.RequireMembershipAsync(ct, CompanyRole.Owner, CompanyRole.Recruiter);

        var note = await ctx.ApplicationNotes.FirstOrDefaultAsync(n => n.Id == request.NoteId, ct)
            ?? throw new MarketNotFoundException($"Bilješka (ID={request.NoteId}) nije pronađena.");

        if (note.AuthorUserId != membership.UserId && membership.Role != CompanyRole.Owner)
            throw new MarketForbiddenException("Bilješku može obrisati autor bilješke ili vlasnik firme.");

        ctx.ApplicationNotes.Remove(note);
        await ctx.SaveChangesAsync(ct);
    }
}
