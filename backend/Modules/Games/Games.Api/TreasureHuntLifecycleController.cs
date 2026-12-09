using Games.Application.TreasureHuntLifecycle;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Games.Api;

[ApiController]
[Route("api/games/treasure-hunts")]
[Authorize(Roles = "administrator")]
public sealed class TreasureHuntLifecycleController : ControllerBase
{
    private readonly TreasureHuntLifecycleService _lifecycleService;

    public TreasureHuntLifecycleController(TreasureHuntLifecycleService lifecycleService)
    {
        _lifecycleService = lifecycleService;
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _lifecycleService.DeleteAsync(id);
        return NoContent();
    }
}
