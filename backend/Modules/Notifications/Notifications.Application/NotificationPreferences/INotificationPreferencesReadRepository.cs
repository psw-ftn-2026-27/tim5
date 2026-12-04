namespace Notifications.Application.NotificationPreferences;

public interface INotificationPreferencesReadRepository
{
    Task<List<NotificationTypePreferenceDto>> GetByUserAsync(Guid userId);
}
