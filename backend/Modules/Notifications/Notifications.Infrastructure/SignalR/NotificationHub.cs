using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Notifications.Infrastructure.SignalR;

// The live connection only carries messages from the server, so the hub has no methods a client
// calls. Only a signed-in user can connect, and the connection belongs to the user in the token.
[Authorize]
internal sealed class NotificationHub : Hub
{
}
