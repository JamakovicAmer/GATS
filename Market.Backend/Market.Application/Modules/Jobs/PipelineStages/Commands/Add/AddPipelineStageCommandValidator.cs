using Market.Application.Modules.Jobs.PipelineStages.Common;

namespace Market.Application.Modules.Jobs.PipelineStages.Commands.Add;

public sealed class AddPipelineStageCommandValidator : AbstractValidator<AddPipelineStageCommand>
{
    public AddPipelineStageCommandValidator()
    {
        RuleFor(x => x.Name).ValidStageName();
    }
}
