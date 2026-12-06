namespace Market.Application.Modules.Lookups.Queries.GetAll;

public sealed class GetLookupsQueryDto
{
    /// <summary>Ordered by country, then by name.</summary>
    public required List<CityLookupDto> Cities { get; init; }

    /// <summary>Ordered by name.</summary>
    public required List<LookupItemDto> Industries { get; init; }

    /// <summary>Ordered by name.</summary>
    public required List<LookupItemDto> JobCategories { get; init; }

    /// <summary>Ordered by Id (the order in which the values were seeded).</summary>
    public required List<LookupItemDto> EmploymentTypes { get; init; }

    /// <summary>Ordered from the least to the most senior level.</summary>
    public required List<LookupItemDto> SeniorityLevels { get; init; }

    /// <summary>Ordered by Id (the order in which the values were seeded).</summary>
    public required List<LookupItemDto> WorkModes { get; init; }
}

public sealed class LookupItemDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
}

public sealed class CityLookupDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }

    /// <summary>ISO 3166-1 alpha-2, e.g. "BA".</summary>
    public required string CountryCode { get; init; }
}
