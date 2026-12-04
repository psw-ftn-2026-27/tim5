namespace Shared.Mail.Infrastructure.Smtp;

// Read from the Mail section of the configuration; in development it points at Mailpit.
internal sealed class MailSettings
{
    public string Host { get; set; } = "";
    public int Port { get; set; }
    public string From { get; set; } = "";
}
