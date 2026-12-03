using Notifications.Application.NotificationInbox;
using Shared.Domain;

namespace Notifications.Application.Notifications;

public interface INotificationReadRepository
{
    Task<int> CountUnreadAsync(Guid recipientId);
    Task<PageResult<NotificationDto>> GetByRecipientAsync(Guid recipientId, int page, int pageSize);
}
