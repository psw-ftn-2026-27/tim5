using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Notifications.Application.NotificationDemo;

namespace Notifications.Api;

[ApiController]
[Route("api/notifications/demo")]
[Authorize(Roles = "administrator")]
public sealed class NotificationDemoController : ControllerBase
{
    private readonly NotificationDemoService _demoService;

    public NotificationDemoController(NotificationDemoService demoService)
    {
        _demoService = demoService;
    }

    [HttpPost]
    public async Task<ActionResult> SendDemo(NotificationDemoInputDto dto)
    {
        await _demoService.SendDemoAsync(dto);
        return NoContent();
    }
}
