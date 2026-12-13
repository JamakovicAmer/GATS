using Market.Application.Modules.Jobs.PipelineStages.Common;

namespace Market.Application.Modules.Jobs.PipelineStages.Commands.Rename;

public sealed class RenamePipelineStageCommandValidator : AbstractValidator<RenamePipelineStageCommand>
{
    public RenamePipelineStageCommandValidator()
    {
        RuleFor(x => x.Name).ValidStageName();
    }
}
