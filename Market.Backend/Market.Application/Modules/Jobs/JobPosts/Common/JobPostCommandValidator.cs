using Market.Domain.Entities.Jobs;

namespace Market.Application.Modules.Jobs.JobPosts.Common;

/// <summary>
/// Rules of a job post that need no database. The handlers check that the lookups and the currency exist.
/// </summary>
public abstract class JobPostCommandValidator<TCommand> : AbstractValidator<TCommand>
    where TCommand : JobPostCommandBase
{
    protected JobPostCommandValidator(TimeProvider timeProvider)
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Naslov oglasa je obavezan.")
            .MaximumLength(JobPostEntity.Constraints.TitleMaxLength)
            .WithMessage($"Naslov može imati najviše {JobPostEntity.Constraints.TitleMaxLength} znakova.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Opis oglasa je obavezan.")
            .MaximumLength(JobPostEntity.Constraints.DescriptionMaxLength)
            .WithMessage($"Opis može imati najviše {JobPostEntity.Constraints.DescriptionMaxLength} znakova.");

        RuleFor(x => x.CityId).GreaterThan(0).WithMessage("Grad je obavezan.");
        RuleFor(x => x.JobCategoryId).GreaterThan(0).WithMessage("Kategorija posla je obavezna.");
        RuleFor(x => x.EmploymentTypeId).GreaterThan(0).WithMessage("Vrsta zaposlenja je obavezna.");
        RuleFor(x => x.SeniorityLevelId).GreaterThan(0).WithMessage("Nivo iskustva je obavezan.");
        RuleFor(x => x.WorkModeId).GreaterThan(0).WithMessage("Način rada je obavezan.");
        RuleFor(x => x.SalaryCurrencyId).GreaterThan(0).WithMessage("Valuta plate je obavezna.");

        RuleFor(x => x.SalaryMin)
            .InclusiveBetween(0m, JobPostEntity.Constraints.MaxSalary)
            .WithMessage($"Plata mora biti između 0 i {JobPostEntity.Constraints.MaxSalary:0}.")
            .PrecisionScale(18, JobPostEntity.Constraints.SalaryDecimals, ignoreTrailingZeros: true)
            .WithMessage($"Plata može imati najviše {JobPostEntity.Constraints.SalaryDecimals} decimale.")
            .When(x => x.SalaryMin is not null);

        RuleFor(x => x.SalaryMax)
            .InclusiveBetween(0m, JobPostEntity.Constraints.MaxSalary)
            .WithMessage($"Plata mora biti između 0 i {JobPostEntity.Constraints.MaxSalary:0}.")
            .PrecisionScale(18, JobPostEntity.Constraints.SalaryDecimals, ignoreTrailingZeros: true)
            .WithMessage($"Plata može imati najviše {JobPostEntity.Constraints.SalaryDecimals} decimale.")
            .When(x => x.SalaryMax is not null);

        RuleFor(x => x.SalaryMax)
            .GreaterThanOrEqualTo(x => x.SalaryMin!.Value)
            .When(x => x.SalaryMin is not null && x.SalaryMax is not null)
            .WithMessage("Najveća plata ne može biti manja od najmanje.");

        RuleFor(x => x.OpenPositions)
            .InclusiveBetween(JobPostEntity.Constraints.MinOpenPositions, JobPostEntity.Constraints.MaxOpenPositions)
            .WithMessage($"Broj pozicija mora biti između {JobPostEntity.Constraints.MinOpenPositions} i {JobPostEntity.Constraints.MaxOpenPositions}.");

        // Today is allowed (applications close at the end of the day); at most one year ahead
        RuleFor(x => x.ApplicationDeadline)
            .Must(date =>
            {
                var today = timeProvider.GetUtcNow().UtcDateTime.Date;
                return date.Date >= today && date.Date <= today.AddDays(JobPostEntity.Constraints.MaxDeadlineDays);
            })
            .WithMessage($"Rok za prijave mora biti između danas i {JobPostEntity.Constraints.MaxDeadlineDays} dana od danas.");
    }
}
