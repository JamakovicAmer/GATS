using Market.Domain.Entities.Applications;

namespace Market.Application.Modules.Applications.Notes.Commands.Add;

public sealed class AddApplicationNoteCommandValidator : AbstractValidator<AddApplicationNoteCommand>
{
    public AddApplicationNoteCommandValidator()
    {
        RuleFor(x => x.Text)
            .Must(t => !string.IsNullOrWhiteSpace(t)).WithMessage("Bilješka je obavezna.")
            .MaximumLength(ApplicationNoteEntity.Constraints.TextMaxLength)
            .WithMessage($"Bilješka može imati najviše {ApplicationNoteEntity.Constraints.TextMaxLength} znakova.");
    }
}
