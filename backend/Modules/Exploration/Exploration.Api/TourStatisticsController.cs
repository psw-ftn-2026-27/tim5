using Exploration.Application.TourStatistics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;

namespace Exploration.Api;

[ApiController]
[Route("api/exploration/tours")]
[Authorize(Roles = "explorer")]
public sealed class TourStatisticsController : ControllerBase
{
    private readonly TourStatisticsQueries _statisticsQueries;

    public TourStatisticsController(TourStatisticsQueries statisticsQueries)
    {
        _statisticsQueries = statisticsQueries;
    }

    [HttpGet("mine/{id:guid}/statistics")]
    public async Task<ActionResult<TourExecutionStatisticsDto>> GetExecutionStatistics(Guid id)
    {
        return await _statisticsQueries.GetExecutionStatisticsAsync(id, User.GetUserId());
    }

    [HttpGet("mine/{id:guid}/statistics/ratings")]
    public async Task<ActionResult<List<MonthlyRatingDto>>> GetRatingsByMonth(Guid id)
    {
        return await _statisticsQueries.GetRatingsByMonthAsync(id, User.GetUserId());
    }
}
