namespace Notifications.Application.NotificationPreferences;

public sealed class NotificationPreferencesQueries
{
    private readonly INotificationPreferencesReadRepository _preferencesReadRepository;

    public NotificationPreferencesQueries(INotificationPreferencesReadRepository preferencesReadRepository)
    {
        _preferencesReadRepository = preferencesReadRepository;
    }

    public Task<List<NotificationTypePreferenceDto>> GetMineAsync(Guid userId)
    {
        return _preferencesReadRepository.GetByUserAsync(userId);
    }
}
