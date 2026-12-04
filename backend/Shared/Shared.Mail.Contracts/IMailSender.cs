namespace Shared.Mail.Contracts;

// The single interface through which a module sends mail to users of the platform.
public interface IMailSender
{
    // Fills the template's placeholders such as {teamName} with the data and hands one background
    // delivery to each recipient, given by user ID; the mail service finds the addresses itself.
    // A placeholder without a value rejects the whole mail before anything is handed over.
    void SendMail(string subject, string body, Dictionary<string, string> data, List<Guid> recipientIds);
}
