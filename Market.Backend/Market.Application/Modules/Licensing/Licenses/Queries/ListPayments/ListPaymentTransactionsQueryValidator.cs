using Market.Domain.Entities.Finance;

namespace Market.Application.Modules.Licensing.Licenses.Queries.ListPayments;

public sealed class ListPaymentTransactionsQueryValidator : AbstractValidator<ListPaymentTransactionsQuery>
{
    public ListPaymentTransactionsQueryValidator()
    {
        RuleFor(x => x.Type)
            .IsInEnum().When(x => x.Type is not null)
            .WithMessage("Nepoznat tip transakcije.");

        RuleFor(x => x.Currency)
            .Length(CurrencyEntity.Constraints.CodeLength)
            .When(x => !string.IsNullOrWhiteSpace(x.Currency))
            .WithMessage("Oznaka valute mora imati tačno 3 slova (npr. EUR).");

        RuleFor(x => x.ToUtc)
            .GreaterThanOrEqualTo(x => x.FromUtc)
            .When(x => x.FromUtc is not null && x.ToUtc is not null)
            .WithMessage("Datum \"do\" ne može biti prije datuma \"od\".");
    }
}
