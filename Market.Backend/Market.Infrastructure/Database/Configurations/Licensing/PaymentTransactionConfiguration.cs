using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Licensing;

namespace Market.Infrastructure.Database.Configurations.Licensing;

public sealed class PaymentTransactionConfiguration : IEntityTypeConfiguration<PaymentTransactionEntity>
{
    public void Configure(EntityTypeBuilder<PaymentTransactionEntity> builder)
    {
        builder.ToTable("PaymentTransactions");

        builder
            .Property(x => x.Type)
            .HasConversion<int>();

        builder
            .Property(x => x.Reference)
            .IsRequired()
            .HasMaxLength(PaymentTransactionEntity.Constraints.ReferenceMaxLength);

        builder.HasIndex(x => x.Reference).IsUnique();

        // amounts use decimal(18,2) from the convention; rates use the same precision as ExchangeRates
        builder
            .Property(x => x.ExchangeRate)
            .HasPrecision(ExchangeRateEntity.Constraints.RatePrecision, ExchangeRateEntity.Constraints.RateScale);

        builder
            .Property(x => x.RateToBase)
            .HasPrecision(ExchangeRateEntity.Constraints.RatePrecision, ExchangeRateEntity.Constraints.RateScale);

        // payment history of a company, newest first
        builder.HasIndex(x => new { x.CompanyId, x.CreatedAtUtc });

        builder
            .HasOne(x => x.Company)
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.CompanyLicense)
            .WithMany(x => x.Transactions)
            .HasForeignKey(x => x.CompanyLicenseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Currency)
            .WithMany()
            .HasForeignKey(x => x.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.RelatedTransaction)
            .WithMany()
            .HasForeignKey(x => x.RelatedTransactionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.CreatedByUser)
            .WithMany()
            .HasForeignKey(x => x.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
