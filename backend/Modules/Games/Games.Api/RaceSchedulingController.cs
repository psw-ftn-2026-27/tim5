using Games.Application.RaceScheduling;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Games.Api;

[ApiController]
[Route("api/games/races")]
[Authorize(Roles = "administrator")]
public sealed class RaceSchedulingController : ControllerBase
{
    private readonly RaceSchedulingService _schedulingService;
    private readonly RaceSchedulingQueries _schedulingQueries;

    public RaceSchedulingController(RaceSchedulingService schedulingService, RaceSchedulingQueries schedulingQueries)
    {
        _schedulingService = schedulingService;
        _schedulingQueries = schedulingQueries;
    }

    [HttpGet]
    public async Task<ActionResult<List<RaceSummaryDto>>> GetRaces()
    {
        return await _schedulingQueries.GetRacesAsync();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RaceDto>> GetRace(Guid id)
    {
        return await _schedulingQueries.GetRaceAsync(id);
    }

    [HttpGet("schedulable-hunts")]
    public async Task<ActionResult<List<SchedulableHuntDto>>> GetSchedulableHunts()
    {
        return await _schedulingQueries.GetSchedulableHuntsAsync();
    }

    [HttpPost]
    public async Task<ActionResult> Schedule(RaceInputDto dto)
    {
        await _schedulingService.ScheduleAsync(dto);
        return NoContent();
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult> Change(Guid id, RaceChangeDto dto)
    {
        await _schedulingService.ChangeAsync(id, dto);
        return NoContent();
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<ActionResult> Cancel(Guid id)
    {
        await _schedulingService.CancelAsync(id);
        return NoContent();
    }
}
