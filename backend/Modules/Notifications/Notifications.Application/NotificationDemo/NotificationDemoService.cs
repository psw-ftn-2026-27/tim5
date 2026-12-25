using Notifications.Application.NotificationPreferences;
using Notifications.Application.Notifications;
using Notifications.Domain.Notifications;

namespace Notifications.Application.NotificationDemo;

// The demo page lets an administrator check on the server that a notification arrives live.
// It sends an announcement the same way NotificationsApi.SendAsync does: a recipient who disabled
// announcements gets nothing, and the recipient is told only after the save.
public sealed class NotificationDemoService
{
    private const string DemoTitle = "Probno obaveštenje";

    private readonly INotificationRepository _notificationRepository;
    private readonly INotificationPreferencesRepository _preferencesRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRecipientNotifier _recipientNotifier;

    public NotificationDemoService(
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

    public async Task SendDemoAsync(NotificationDemoInputDto dto)
    {
        var preferences = await _preferencesRepository.GetByUserAsync(dto.RecipientId);
        var notification = NotificationDelivery.Create(preferences, dto.RecipientId, NotificationType.Announcement, DemoTitle, dto.Text, null);
        if (notification is null)
        {
            return;
        }

        _notificationRepository.Add(notification);
        await _unitOfWork.SaveChangesAsync();

        await _recipientNotifier.NotifyAsync(dto.RecipientId);
    }
}
