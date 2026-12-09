using Games.Application.TreasureHuntLifecycle;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;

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

    [HttpPost("{id:guid}/publish")]
    public async Task<ActionResult> Publish(Guid id, PriceDto dto)
    {
        await _lifecycleService.PublishAsync(id, User.GetUserId(), dto);
        return NoContent();
    }

    [HttpPost("{id:guid}/retire")]
    public async Task<ActionResult> Retire(Guid id)
    {
        await _lifecycleService.RetireAsync(id);
        return NoContent();
    }

    [HttpPost("{id:guid}/archive")]
    public async Task<ActionResult> Archive(Guid id)
    {
        await _lifecycleService.ArchiveAsync(id);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _lifecycleService.DeleteAsync(id);
        return NoContent();
    }
}
