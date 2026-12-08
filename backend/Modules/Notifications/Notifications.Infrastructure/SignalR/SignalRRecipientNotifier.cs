using Microsoft.AspNetCore.SignalR;
using Notifications.Application;

namespace Notifications.Infrastructure.SignalR;

// Sends to every open connection of the recipient (each tab and device) and to no one else.
// The message carries no payload; the client reads the count and the list again from the server.
internal sealed class SignalRRecipientNotifier : IRecipientNotifier
{
    private readonly IHubContext<NotificationHub> _hubContext;

    public SignalRRecipientNotifier(IHubContext<NotificationHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public Task NotifyAsync(Guid recipientId)
    {
        return _hubContext.Clients.User(recipientId.ToString()).SendAsync("NotificationReceived");
    }
}
