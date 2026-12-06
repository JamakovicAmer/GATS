using Market.Domain.Common;

namespace Market.Domain.Entities.Lookups;

/// <summary>
/// Base class for simple lookup tables (values offered in dropdowns, e.g. cities or work modes).
/// It is not mapped on its own: every lookup has its own table.
/// </summary>
public abstract class LookupEntity : BaseEntity
{
    /// <summary>
    /// Display name, unique within its lookup table.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int NameMaxLength = 100;

        public const int ShortNameMaxLength = 50;
    }
}
