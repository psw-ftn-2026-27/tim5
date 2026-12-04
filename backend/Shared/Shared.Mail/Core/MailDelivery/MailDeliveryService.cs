using Shared.Domain.Exceptions;

namespace Shared.Mail.Core.MailDelivery;

// Hangfire calls this class once for each recipient of a mail. A failure is retried and logged
// by the background job rules of Shared.Jobs.
public sealed class MailDeliveryService
{
    private readonly IUserEmailDirectory _emailDirectory;
    private readonly IMailServer _mailServer;

    public MailDeliveryService(IUserEmailDirectory emailDirectory, IMailServer mailServer)
    {
        _emailDirectory = emailDirectory;
        _mailServer = mailServer;
    }

    public async Task DeliverMailAsync(Guid recipientId, string subject, string body)
    {
        var address = await _emailDirectory.GetEmailAsync(recipientId);
        if (address is null)
        {
            throw new NotFoundException("No user with an email address has this identifier.");
        }

        await _mailServer.SendAsync(address, subject, body);
    }
}
