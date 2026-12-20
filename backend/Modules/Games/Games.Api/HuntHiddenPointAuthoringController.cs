using Games.Application.HuntHiddenPointAuthoring;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;

namespace Games.Api;

[ApiController]
[Route("api/games/treasure-hunts")]
[Authorize(Roles = "administrator")]
public sealed class HuntHiddenPointAuthoringController : ControllerBase
{
    private readonly HuntHiddenPointAuthoringService _hiddenPointService;

    public HuntHiddenPointAuthoringController(HuntHiddenPointAuthoringService hiddenPointService)
    {
        _hiddenPointService = hiddenPointService;
    }

    [HttpPost("{id:guid}/location-challenges/{challengeId:guid}/hidden-points")]
    public async Task<ActionResult> AddHiddenPoint(Guid id, Guid challengeId, HuntHiddenPointInputDto dto)
    {
        await _hiddenPointService.AddHiddenPointAsync(id, challengeId, User.GetUserId(), dto);
        return NoContent();
    }

    [HttpPut("{id:guid}/location-challenges/{challengeId:guid}/hidden-points/{pointId:guid}")]
    public async Task<ActionResult> ChangeHiddenPoint(Guid id, Guid challengeId, Guid pointId, HuntHiddenPointInputDto dto)
    {
        await _hiddenPointService.ChangeHiddenPointAsync(id, challengeId, pointId, User.GetUserId(), dto);
        return NoContent();
    }

    [HttpDelete("{id:guid}/location-challenges/{challengeId:guid}/hidden-points/{pointId:guid}")]
    public async Task<ActionResult> RemoveHiddenPoint(Guid id, Guid challengeId, Guid pointId)
    {
        await _hiddenPointService.RemoveHiddenPointAsync(id, challengeId, pointId);
        return NoContent();
    }
}
