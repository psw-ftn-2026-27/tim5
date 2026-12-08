using Notifications.Application;

namespace Notifications.Tests.Integration;

// The live connection is an out-of-process dependency without a test instance, so the factory
// replaces the SignalR notifier with this double (see backend/AGENTS.md, Testing); it records
// each notified recipient instead of sending a message.
public sealed class RecordingRecipientNotifier : IRecipientNotifier
{
    private readonly NotifiedRecipients _recipients;

    public RecordingRecipientNotifier(NotifiedRecipients recipients)
    {
        _recipients = recipients;
    }

    public Task NotifyAsync(Guid recipientId)
    {
        _recipients.Ids.Add(recipientId);
        return Task.CompletedTask;
    }
}

// Cleared by the base class before every test, the same way Reseed restores the database.
public sealed class NotifiedRecipients
{
    public List<Guid> Ids { get; } = [];
}
