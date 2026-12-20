namespace Notifications.Application;

// Tells a recipient who is connected right now that a new notification arrived. The application
// layer does not know how the message travels or whether anyone is connected; the implementation
// in Infrastructure does.
public interface IRecipientNotifier
{
    Task NotifyAsync(Guid recipientId);
}
