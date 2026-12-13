namespace Market.Application.Modules.Jobs.PipelineStages.Commands.Reorder;

public sealed class ReorderPipelineStagesCommandValidator : AbstractValidator<ReorderPipelineStagesCommand>
{
    public ReorderPipelineStagesCommandValidator()
    {
        RuleFor(x => x.StageIds)
            .NotNull().WithMessage("Redoslijed faza je obavezan.")
            .Must(ids => ids.Distinct().Count() == ids.Count).WithMessage("Svaka faza se može navesti samo jednom.");
    }
}
