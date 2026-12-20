using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Notifications.Application.NotificationPreferences;
using Shared.Api;

namespace Notifications.Api;

[ApiController]
[Route("api/notifications/preferences")]
[Authorize]
public sealed class NotificationPreferencesController : ControllerBase
{
    private readonly NotificationPreferencesService _preferencesService;
    private readonly NotificationPreferencesQueries _preferencesQueries;

    public NotificationPreferencesController(
        NotificationPreferencesService preferencesService,
        NotificationPreferencesQueries preferencesQueries)
    {
        _preferencesService = preferencesService;
        _preferencesQueries = preferencesQueries;
    }

    [HttpGet("mine")]
    public async Task<ActionResult<List<NotificationTypePreferenceDto>>> GetMine()
    {
        return await _preferencesQueries.GetMineAsync(User.GetUserId());
    }

    [HttpPut("mine")]
    public async Task<ActionResult> Save(NotificationPreferencesInputDto dto)
    {
        await _preferencesService.SaveAsync(User.GetUserId(), dto);
        return NoContent();
    }
}
