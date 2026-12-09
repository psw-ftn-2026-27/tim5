using Games.Application.TreasureHuntBrowsing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;

namespace Games.Api;

[ApiController]
[Route("api/games/treasure-hunts")]
[Authorize(Roles = "explorer")]
public sealed class TreasureHuntBrowsingController : ControllerBase
{
    private readonly TreasureHuntBrowsingQueries _browsingQueries;

    public TreasureHuntBrowsingController(TreasureHuntBrowsingQueries browsingQueries)
    {
        _browsingQueries = browsingQueries;
    }

    [HttpGet("published")]
    public async Task<ActionResult<List<TreasureHuntCardDto>>> GetPublished()
    {
        return await _browsingQueries.GetPublishedAsync(User.GetUserId());
    }

    [HttpGet("{id:guid}/details")]
    public async Task<ActionResult<TreasureHuntDetailsDto>> GetDetails(Guid id)
    {
        return await _browsingQueries.GetDetailsAsync(User.GetUserId(), id);
    }
}
