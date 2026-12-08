namespace Market.Domain.Common;

/// <summary>
/// Data that belongs to one company (tenant). All companies share one database, so every such row has a
/// <see cref="CompanyId"/>; the database context shows a company only its own rows (global query filter)
/// and refuses to save rows of another company (see TenantSaveChangesInterceptor in Market.Infrastructure).
/// </summary>
public interface ITenantEntity
{
    int CompanyId { get; set; }
}
