namespace Notifications.Domain.Notifications;

public static class NotificationDelivery
{
    // Returns null when the recipient disabled the type, so the notification is never stored.
    // The notification is built first, so invalid input is rejected whatever the recipient's preferences.
    // The aggregate's name is qualified because the simple name NotificationPreferences means its namespace.
    public static Notification? Create(
        NotificationPreferences.NotificationPreferences? preferences,
        Guid recipientId,
        NotificationType type,
        string title,
        string text,
        string? link)
    {
        var notification = new Notification(recipientId, type, title, text, link, DateTime.UtcNow);

        if (preferences is not null && !preferences.IsEnabled(type))
        {
            return null;
        }

        return notification;
    }
}
