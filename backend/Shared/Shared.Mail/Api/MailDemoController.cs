using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Mail.Core.MailDemo;
using Shared.Mail.Core.MailSending;

namespace Shared.Mail.Api;

// The demo page sends the demo template through the same command modules use.
[ApiController]
[Route("api/platform/mail-demo")]
[Authorize(Roles = "administrator")]
public sealed class MailDemoController : ControllerBase
{
    private readonly MailSendingService _sendingService;
    private readonly MailDemoQueries _demoQueries;

    public MailDemoController(MailSendingService sendingService, MailDemoQueries demoQueries)
    {
        _sendingService = sendingService;
        _demoQueries = demoQueries;
    }

    [HttpGet("users")]
    public async Task<ActionResult<List<DemoUserDto>>> GetDemoUsers()
    {
        return await _demoQueries.GetDemoUsersAsync();
    }

    [HttpPost]
    public ActionResult SendDemoMail(DemoMailDto dto)
    {
        _sendingService.SendMail(DemoMailTemplate.Subject, DemoMailTemplate.Body, dto.Data, dto.RecipientIds);
        return NoContent();
    }
}
