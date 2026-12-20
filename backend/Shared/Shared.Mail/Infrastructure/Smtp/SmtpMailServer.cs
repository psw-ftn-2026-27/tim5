using System.Net.Mail;
using System.Text;
using Microsoft.Extensions.Options;
using Shared.Mail.Core.MailDelivery;

namespace Shared.Mail.Infrastructure.Smtp;

internal sealed class SmtpMailServer : IMailServer
{
    private readonly MailSettings _settings;

    public SmtpMailServer(IOptions<MailSettings> settings)
    {
        _settings = settings.Value;
    }

    public async Task SendAsync(string toAddress, string subject, string body)
    {
        using var message = new MailMessage(_settings.From, toAddress, subject, body);
        message.SubjectEncoding = Encoding.UTF8;
        message.BodyEncoding = Encoding.UTF8;

        using var client = new SmtpClient(_settings.Host, _settings.Port);
        await client.SendMailAsync(message);
    }
}
