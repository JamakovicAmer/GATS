using Market.Domain.Entities.Jobs;

namespace Market.Application.Modules.Jobs.PipelineStages.Common;

/// <summary>Rule for the name of a custom stage (add and rename).</summary>
public static class PipelineStageNameValidator
{
    public static IRuleBuilderOptions<T, string> ValidStageName<T>(this IRuleBuilder<T, string> rule) =>
        rule
            .Must(name => !string.IsNullOrWhiteSpace(name)).WithMessage("Naziv faze je obavezan.")
            .MaximumLength(PipelineStageEntity.Constraints.NameMaxLength)
            .WithMessage($"Naziv faze može imati najviše {PipelineStageEntity.Constraints.NameMaxLength} znakova.");
}
