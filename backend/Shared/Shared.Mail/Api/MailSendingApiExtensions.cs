using Microsoft.Extensions.DependencyInjection;

namespace Shared.Mail.Api;

public static class MailSendingApiExtensions
{
    public static IMvcBuilder AddMailSendingControllers(this IMvcBuilder mvc)
    {
        return mvc.AddApplicationPart(typeof(MailSendingApiExtensions).Assembly);
    }
}
