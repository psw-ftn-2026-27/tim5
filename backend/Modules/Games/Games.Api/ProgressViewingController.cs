using Games.Application.ProgressViewing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Shared.Domain;

namespace Games.Api;

[ApiController]
[Route("api/games/progress")]
[Authorize(Roles = "explorer")]
public sealed class ProgressViewingController : ControllerBase
{
    private readonly ProgressViewingQueries _progressQueries;

    public ProgressViewingController(ProgressViewingQueries progressQueries)
    {
        _progressQueries = progressQueries;
    }

    [HttpGet]
    public async Task<ActionResult<PlayerProgressDto>> GetProgress()
    {
        return await _progressQueries.GetProgressAsync(User.GetUserId());
    }

    [HttpGet("xp-history")]
    public async Task<ActionResult<PageResult<XpGainDto>>> GetXpHistory(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        return await _progressQueries.GetXpHistoryAsync(User.GetUserId(), page, pageSize);
    }

    [HttpGet("badges")]
    public async Task<ActionResult<List<BadgeDto>>> GetBadges()
    {
        return await _progressQueries.GetBadgesAsync(User.GetUserId());
    }
}
