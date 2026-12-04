namespace Notifications.Application.NotificationPreferences;

// The aggregate's name is qualified because, inside Notifications.Application, the simple name
// NotificationPreferences means this folder's namespace.
public interface INotificationPreferencesRepository
{
    Task<Domain.NotificationPreferences.NotificationPreferences?> GetByUserAsync(Guid userId);
    void Add(Domain.NotificationPreferences.NotificationPreferences preferences);
}
