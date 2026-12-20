using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Notifications.Domain.Notifications;

public sealed class Notification : AggregateRoot
{
    public Guid RecipientId { get; private set; }
    public NotificationType Type { get; private set; }
    public string Title { get; private set; }
    public string Text { get; private set; }
    public string? Link { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public bool IsRead { get; private set; }

    private Notification()
    {
        Title = null!;
        Text = null!;
    }

    public Notification(Guid recipientId, NotificationType type, string title, string text, string? link, DateTime createdAt)
        : base(Guid.NewGuid())
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("A notification requires a title.");
        }
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new DomainException("A notification requires a text.");
        }
        if (link is not null && (!link.StartsWith('/') || link.StartsWith("//")))
        {
            throw new DomainException("A notification link must lead to a page of the platform and start with '/'.");
        }

        RecipientId = recipientId;
        Type = type;
        Title = title;
        Text = text;
        Link = link;
        CreatedAt = createdAt;
        IsRead = false;
    }

    public void MarkAsRead(Guid requesterId)
    {
        EnsureRecipient(requesterId);

        IsRead = true;
    }

    public void Delete(Guid requesterId)
    {
        EnsureRecipient(requesterId);
    }

    private void EnsureRecipient(Guid requesterId)
    {
        if (requesterId != RecipientId)
        {
            throw new DomainException("Only the recipient can mark or delete a notification.");
        }
    }
}
