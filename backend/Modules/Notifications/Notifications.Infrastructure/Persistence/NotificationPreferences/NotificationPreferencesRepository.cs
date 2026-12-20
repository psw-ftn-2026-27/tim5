using Microsoft.EntityFrameworkCore;
using Notifications.Application.NotificationPreferences;

namespace Notifications.Infrastructure.Persistence.NotificationPreferences;

internal sealed class NotificationPreferencesRepository : INotificationPreferencesRepository
{
    private readonly NotificationsDbContext _dbContext;

    public NotificationPreferencesRepository(NotificationsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Domain.NotificationPreferences.NotificationPreferences?> GetByUserAsync(Guid userId)
    {
        return _dbContext.NotificationPreferences.FirstOrDefaultAsync(preferences => preferences.UserId == userId);
    }

    public void Add(Domain.NotificationPreferences.NotificationPreferences preferences)
    {
        _dbContext.NotificationPreferences.Add(preferences);
    }
}
