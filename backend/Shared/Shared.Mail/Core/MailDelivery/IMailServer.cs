namespace Shared.Mail.Core.MailDelivery;

// The port to the mail server (SMTP), implemented in Infrastructure.
public interface IMailServer
{
    Task SendAsync(string toAddress, string subject, string body);
}
