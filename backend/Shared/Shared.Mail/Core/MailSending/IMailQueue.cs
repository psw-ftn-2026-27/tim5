namespace Shared.Mail.Core.MailSending;

// The port to the library that persists and runs the deliveries (Hangfire), implemented in Infrastructure.
public interface IMailQueue
{
    void EnqueueDelivery(Guid recipientId, string subject, string body);
}
