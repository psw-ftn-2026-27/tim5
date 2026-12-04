using Notifications.Domain.Notifications;

namespace Notifications.Application.NotificationPreferences;

public sealed record NotificationPreferencesInputDto(List<NotificationType> DisabledTypes);
