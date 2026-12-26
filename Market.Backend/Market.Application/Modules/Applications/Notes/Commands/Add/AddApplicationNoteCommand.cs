namespace Market.Application.Modules.Applications.Notes.Commands.Add;

/// <summary>New internal note on an application (Owner, Recruiter). Returns the id of the note.</summary>
public sealed class AddApplicationNoteCommand : IRequest<int>
{
    [JsonIgnore]
    public int ApplicationId { get; set; }

    public string Text { get; set; } = string.Empty;
}
