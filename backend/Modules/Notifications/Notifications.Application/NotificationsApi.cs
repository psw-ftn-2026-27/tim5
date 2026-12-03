using Notifications.Application.Notifications;
using Notifications.Contracts;
using Notifications.Domain.Notifications;

namespace Notifications.Application;

public sealed class NotificationsApi : INotificationsApi
{
    private readonly INotificationRepository _notificationRepository;
    private readonly IUnitOfWork _unitOfWork;

    public NotificationsApi(INotificationRepository notificationRepository, IUnitOfWork unitOfWork)
    {
        _notificationRepository = notificationRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task SendAsync(Guid recipientId, Contracts.NotificationType type, string title, string text, string? link)
    {
        var notification = new Notification(recipientId, ToDomainType(type), title, text, link, DateTime.UtcNow);

        _notificationRepository.Add(notification);
        await _unitOfWork.SaveChangesAsync();
    }

    // The contract carries its own copy of the type list, because Contracts does not
    // reference the domain. Each contract value is translated to the domain value of the same name.
    private static Domain.Notifications.NotificationType ToDomainType(Contracts.NotificationType type)
    {
        return type switch
        {
            Contracts.NotificationType.Payment => Domain.Notifications.NotificationType.Payment,
            Contracts.NotificationType.Club => Domain.Notifications.NotificationType.Club,
            Contracts.NotificationType.Announcement => Domain.Notifications.NotificationType.Announcement,
            Contracts.NotificationType.Challenge => Domain.Notifications.NotificationType.Challenge,
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown notification type.")
        };
    }
}
