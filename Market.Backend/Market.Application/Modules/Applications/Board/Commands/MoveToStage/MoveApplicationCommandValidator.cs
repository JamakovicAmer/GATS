namespace Market.Application.Modules.Applications.Board.Commands.MoveToStage;

public sealed class MoveApplicationCommandValidator : AbstractValidator<MoveApplicationCommand>
{
    public MoveApplicationCommandValidator()
    {
        RuleFor(x => x.StageId).GreaterThan(0).WithMessage("Faza je obavezna.");
    }
}
