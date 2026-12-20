using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Mail.Contracts;
using Shared.Mail.Core.MailDelivery;
using Shared.Mail.Core.MailDemo;
using Shared.Mail.Core.MailSending;
using Shared.Mail.Infrastructure.Hangfire;
using Shared.Mail.Infrastructure.Smtp;

namespace Shared.Mail.Infrastructure;

public static class MailSendingExtensions
{
    // Hangfire itself is configured by AddJobScheduling in Shared.Jobs; the user's address and the
    // demo page's list of users come from IUserEmailDirectory and IDemoUserDirectory, which
    // AddIdentityModule registers.
    public static IServiceCollection AddMailSending(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<MailSettings>(configuration.GetSection("Mail"));

        services.AddScoped<IMailQueue, HangfireMailQueue>();
        services.AddScoped<IMailServer, SmtpMailServer>();

        services.AddScoped<MailSendingService>();
        services.AddScoped<IMailSender>(provider => provider.GetRequiredService<MailSendingService>());
        services.AddScoped<MailDeliveryService>();
        services.AddScoped<MailDemoQueries>();

        return services;
    }
}
