using Market.Domain.Common;
using Market.Domain.Entities.Companies;
using Market.Domain.Entities.Finance;

namespace Market.Domain.Entities.Licensing;

/// <summary>
/// A license that a company bought (or activated for free). The plan's name, price and limits are copied
/// at the moment of purchase, so later changes of the plan do not change licenses that were already bought.
/// </summary>
public class CompanyLicenseEntity : BaseEntity, ITenantEntity
{
    public int CompanyId { get; set; }
    public CompanyEntity? Company { get; set; }

    public int LicensePlanId { get; set; }
    public LicensePlanEntity? LicensePlan { get; set; }

    public string PlanName { get; set; } = string.Empty;

    /// <summary>Plan price at the moment of purchase, in <see cref="PlanCurrency"/>.</summary>
    public decimal PlanPrice { get; set; }

    public int PlanCurrencyId { get; set; }
    public CurrencyEntity? PlanCurrency { get; set; }

    /// <summary>Null = unlimited.</summary>
    public int? MaxActiveJobPosts { get; set; }

    public bool IsFree { get; set; }

    public DateTime StartsAtUtc { get; set; }
    public DateTime EndsAtUtc { get; set; }

    public LicenseStatus Status { get; set; }

    public DateTime? CancelledAtUtc { get; set; }

    public ICollection<PaymentTransactionEntity> Transactions { get; set; } = new List<PaymentTransactionEntity>();

    /// <summary>Valid at <paramref name="nowUtc"/>: not cancelled and not expired.</summary>
    public bool IsValidAt(DateTime nowUtc) =>
        Status == LicenseStatus.Active && StartsAtUtc <= nowUtc && nowUtc < EndsAtUtc;
}
