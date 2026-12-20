using Games.Application.LeaderboardViewing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Games.Api;

// Every signed-in user sees a hunt's leaderboard, explorer and administrator alike.
[ApiController]
[Route("api/games/treasure-hunts")]
[Authorize]
public sealed class LeaderboardViewingController : ControllerBase
{
    private readonly LeaderboardViewingQueries _leaderboardQueries;

    public LeaderboardViewingController(LeaderboardViewingQueries leaderboardQueries)
    {
        _leaderboardQueries = leaderboardQueries;
    }

    [HttpGet("{id:guid}/leaderboard")]
    public async Task<ActionResult<LeaderboardDto>> GetLeaderboard(
        Guid id,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        return await _leaderboardQueries.GetLeaderboardAsync(id, page, pageSize);
    }
}
