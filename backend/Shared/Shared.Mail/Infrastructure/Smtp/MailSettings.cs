namespace Shared.Mail.Infrastructure.Smtp;

// Read from the Mail section of the configuration; in development it points at Mailpit, which
// needs neither a login nor encryption, so Username, Password and EnableSsl stay unset there.
// On the server they hold the external SMTP service's account; EnableSsl turns on STARTTLS.
internal sealed class MailSettings
{
    public string Host { get; set; } = "";
    public int Port { get; set; }
    public string From { get; set; } = "";
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public bool EnableSsl { get; set; }
}
