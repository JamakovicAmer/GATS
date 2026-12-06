using Market.Application.Modules.Lookups.Queries.GetAll;

namespace Market.API.Controllers;

/// <summary>
/// Lookup lists (cities, industries, job categories, employment types, seniority levels, work modes)
/// for dropdowns and filters.
/// </summary>
[ApiController]
[Route("[controller]")]
public class LookupsController(ISender sender) : ControllerBase
{
    /// <summary>
    /// All lookup lists in one response. Anonymous, because the public job search uses them as filters.
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    public async Task<GetLookupsQueryDto> GetAll(CancellationToken ct)
    {
        var result = await sender.Send(new GetLookupsQuery(), ct);
        return result;
    }
}
