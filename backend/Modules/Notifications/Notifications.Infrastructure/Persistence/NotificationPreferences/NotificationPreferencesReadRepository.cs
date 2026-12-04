using Microsoft.EntityFrameworkCore;
using Notifications.Application.NotificationPreferences;
using Notifications.Domain.Notifications;

namespace Notifications.Infrastructure.Persistence.NotificationPreferences;

internal sealed class NotificationPreferencesReadRepository : INotificationPreferencesReadRepository
{
    private readonly NotificationsDbContext _dbContext;

    public NotificationPreferencesReadRepository(NotificationsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // Every type is listed, so a type the platform adds later shows up enabled without a client change.
    public async Task<List<NotificationTypePreferenceDto>> GetByUserAsync(Guid userId)
    {
        var disabledTypes = await _dbContext.NotificationPreferences
            .Where(preferences => preferences.UserId == userId)
            .Select(preferences => preferences.DisabledTypes)
            .FirstOrDefaultAsync() ?? [];

        return Enum.GetValues<NotificationType>()
            .Select(type => new NotificationTypePreferenceDto(type, !disabledTypes.Contains(type)))
            .ToList();
    }
}
