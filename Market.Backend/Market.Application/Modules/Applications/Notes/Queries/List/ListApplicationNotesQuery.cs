namespace Market.Application.Modules.Applications.Notes.Queries.List;

/// <summary>Notes of an application, newest first (every member). A short list, so there is no paging.</summary>
public sealed class ListApplicationNotesQuery : IRequest<List<ListApplicationNotesQueryDto>>
{
    public required int ApplicationId { get; init; }
}

public sealed class ListApplicationNotesQueryDto
{
    public required int Id { get; init; }
    public required string Text { get; init; }
    public required string AuthorName { get; init; }
    public required DateTime CreatedAtUtc { get; init; }

    /// <summary>The current user may delete the note (author or Owner), so the page shows the delete button.</summary>
    public required bool CanDelete { get; init; }
}
