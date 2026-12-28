using Games.Application.RaceRegistration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;

namespace Games.Api;

// Routed apart from the administrator's api/games/races, because an explorer has pages of their own.
[ApiController]
[Route("api/games/open-races")]
[Authorize(Roles = "explorer")]
public sealed class RaceRegistrationController : ControllerBase
{
    private readonly RaceRegistrationService _registrationService;
    private readonly RaceRegistrationQueries _registrationQueries;

    public RaceRegistrationController(
        RaceRegistrationService registrationService,
        RaceRegistrationQueries registrationQueries)
    {
        _registrationService = registrationService;
        _registrationQueries = registrationQueries;
    }

    [HttpGet]
    public async Task<ActionResult<OpenRacesDto>> SearchRaces([FromQuery] RaceSearchDto search)
    {
        return await _registrationQueries.SearchRacesAsync(User.GetUserId(), search);
    }

    // A literal segment, so it never matches the {id:guid} route below.
    [HttpGet("mine")]
    public async Task<ActionResult<List<MyRaceDto>>> GetMyRaces()
    {
        return await _registrationQueries.GetMyRacesAsync(User.GetUserId());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OpenRaceDto>> GetOpenRace(Guid id)
    {
        return await _registrationQueries.GetOpenRaceAsync(User.GetUserId(), id);
    }

    [HttpPost("{id:guid}/teams")]
    public async Task<ActionResult> RegisterTeam(Guid id, TeamInputDto dto)
    {
        await _registrationService.RegisterTeamAsync(User.GetUserId(), id, dto);
        return NoContent();
    }

    [HttpPost("teams/join")]
    public async Task<ActionResult<JoinedRaceDto>> JoinTeam(TeamCodeDto dto)
    {
        return await _registrationService.JoinTeamAsync(User.GetUserId(), dto);
    }

    [HttpPost("{id:guid}/teams/leave")]
    public async Task<ActionResult> LeaveTeam(Guid id)
    {
        await _registrationService.LeaveTeamAsync(User.GetUserId(), id);
        return NoContent();
    }
}
