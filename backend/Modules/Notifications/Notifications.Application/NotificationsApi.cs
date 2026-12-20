using Notifications.Application.NotificationPreferences;
using Notifications.Application.Notifications;
using Notifications.Contracts;
using Notifications.Domain.Notifications;

namespace Notifications.Application;

public sealed class NotificationsApi : INotificationsApi
{
    private readonly INotificationRepository _notificationRepository;
    private readonly INotificationPreferencesRepository _preferencesRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRecipientNotifier _recipientNotifier;

    public NotificationsApi(
        INotificationRepository notificationRepository,
        INotificationPreferencesRepository preferencesRepository,
        IUnitOfWork unitOfWork,
        IRecipientNotifier recipientNotifier)
    {
        _notificationRepository = notificationRepository;
        _preferencesRepository = preferencesRepository;
        _unitOfWork = unitOfWork;
        _recipientNotifier = recipientNotifier;
    }

    // A notification of a type the recipient disabled is not created. The caller sees the same
    // outcome either way, so the sending module never learns the recipient's preferences.
    // The recipient is told only after the save, so a live message never announces a notification
    // that is not in the database.
    public async Task SendAsync(Guid recipientId, Contracts.NotificationType type, string title, string text, string? link)
    {
        var preferences = await _preferencesRepository.GetByUserAsync(recipientId);
        var notification = NotificationDelivery.Create(preferences, recipientId, ToDomainType(type), title, text, link);
        if (notification is null)
        {
            return;
        }

        _notificationRepository.Add(notification);
        await _unitOfWork.SaveChangesAsync();

        await _recipientNotifier.NotifyAsync(recipientId);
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
