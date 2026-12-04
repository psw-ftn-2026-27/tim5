using Shared.Domain.Mail;
using Shared.Mail.Contracts;

namespace Shared.Mail.Core.MailSending;

// The template is rendered once, while the module's request is still running, so missing data
// rejects the mail at once. Each recipient then gets a delivery of their own, so a failure for
// one recipient is retried without sending the mail to the others again.
public sealed class MailSendingService : IMailSender
{
    private readonly IMailQueue _mailQueue;

    public MailSendingService(IMailQueue mailQueue)
    {
        _mailQueue = mailQueue;
    }

    public void SendMail(string subject, string body, Dictionary<string, string> data, List<Guid> recipientIds)
    {
        var mail = new MailTemplate(subject, body).Render(data);

        foreach (var recipientId in recipientIds)
        {
            _mailQueue.EnqueueDelivery(recipientId, mail.Subject, mail.Body);
        }
    }
}
