namespace Market.Application.Modules.Applications.Notes.Commands.Delete;

/// <summary>Deletes a note (soft delete). Allowed to the author of the note and to the Owner of the company.</summary>
public sealed class DeleteApplicationNoteCommand : IRequest
{
    public required int NoteId { get; init; }
}
