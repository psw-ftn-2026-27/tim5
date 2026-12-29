using Games.Application.DeadlineTracking;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;

namespace Games.Api;

[ApiController]
[Route("api/games/deadlines")]
[Authorize(Roles = "explorer")]
public sealed class DeadlineTrackingController : ControllerBase
{
    private readonly DeadlineTrackingService _deadlineService;
    private readonly DeadlineTrackingQueries _deadlineQueries;

    public DeadlineTrackingController(DeadlineTrackingService deadlineService, DeadlineTrackingQueries deadlineQueries)
    {
        _deadlineService = deadlineService;
        _deadlineQueries = deadlineQueries;
    }

    [HttpGet]
    public async Task<ActionResult<List<DeadlineDto>>> GetDeadlines()
    {
        return await _deadlineQueries.GetDeadlinesAsync(User.GetUserId());
    }

    [HttpPut("reminder")]
    public async Task<ActionResult> SetReminder(ReminderInputDto dto)
    {
        await _deadlineService.SetReminderAsync(User.GetUserId(), dto);
        return NoContent();
    }

    [HttpDelete("reminder")]
    public async Task<ActionResult> RemoveReminder([FromQuery] DeadlineReferenceDto deadline)
    {
        await _deadlineService.RemoveReminderAsync(User.GetUserId(), deadline);
        return NoContent();
    }
}
