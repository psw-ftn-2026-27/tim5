using Hangfire;
using Shared.Mail.Core.MailDelivery;
using Shared.Mail.Core.MailSending;

namespace Shared.Mail.Infrastructure.Hangfire;

// A plain Hangfire job per recipient, without a ScheduledJob row: a mail is sent now, not at a point in time.
internal sealed class HangfireMailQueue : IMailQueue
{
    private readonly IBackgroundJobClient _backgroundJobs;

    public HangfireMailQueue(IBackgroundJobClient backgroundJobs)
    {
        _backgroundJobs = backgroundJobs;
    }

    public void EnqueueDelivery(Guid recipientId, string subject, string body)
    {
        _backgroundJobs.Enqueue<MailDeliveryService>(
            service => service.DeliverMailAsync(recipientId, subject, body));
    }
}
