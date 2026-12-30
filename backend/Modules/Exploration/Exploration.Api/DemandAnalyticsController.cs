using Exploration.Application.DemandAnalytics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Exploration.Api;

[ApiController]
[Route("api/exploration/location-searches")]
[Authorize(Roles = "explorer")]
public sealed class DemandAnalyticsController : ControllerBase
{
    private readonly DemandAnalyticsQueries _demandQueries;

    public DemandAnalyticsController(DemandAnalyticsQueries demandQueries)
    {
        _demandQueries = demandQueries;
    }

    [HttpGet("demand")]
    public async Task<ActionResult<DemandDto>> GetDemand(
        [FromQuery] double latitude,
        [FromQuery] double longitude,
        [FromQuery] double radiusInKm,
        [FromQuery] DateOnly from,
        [FromQuery] DateOnly to)
    {
        return await _demandQueries.GetDemandAsync(latitude, longitude, radiusInKm, from, to);
    }

    [HttpGet("demand/zones/{row:int}/{column:int}")]
    public async Task<ActionResult<ZoneDemandDto>> GetZoneDemand(
        int row,
        int column,
        [FromQuery] DateOnly from,
        [FromQuery] DateOnly to)
    {
        return await _demandQueries.GetZoneDemandAsync(row, column, from, to);
    }
}
