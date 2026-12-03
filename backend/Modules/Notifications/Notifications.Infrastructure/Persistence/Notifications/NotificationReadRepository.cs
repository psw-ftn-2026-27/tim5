using Microsoft.EntityFrameworkCore;
using Notifications.Application.NotificationInbox;
using Notifications.Application.Notifications;
using Shared.Domain;

namespace Notifications.Infrastructure.Persistence.Notifications;

internal sealed class NotificationReadRepository : INotificationReadRepository
{
    private readonly NotificationsDbContext _dbContext;

    public NotificationReadRepository(NotificationsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<int> CountUnreadAsync(Guid recipientId)
    {
        return _dbContext.Notifications
            .CountAsync(notification => notification.RecipientId == recipientId && !notification.IsRead);
    }

    public async Task<PageResult<NotificationDto>> GetByRecipientAsync(Guid recipientId, int page, int pageSize)
    {
        var notifications = _dbContext.Notifications
            .Where(notification => notification.RecipientId == recipientId)
            .OrderByDescending(notification => notification.CreatedAt);

        var totalCount = await notifications.CountAsync();
        var items = await notifications
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(notification => new NotificationDto(
                notification.Id,
                notification.Type,
                notification.Title,
                notification.Text,
                notification.Link,
                notification.CreatedAt,
                notification.IsRead))
            .ToListAsync();

        return new PageResult<NotificationDto>(items, totalCount);
    }
}
