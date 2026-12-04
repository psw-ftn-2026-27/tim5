using Notifications.Domain.Notifications;

namespace Notifications.Application.NotificationPreferences;

public sealed record NotificationTypePreferenceDto(NotificationType Type, bool IsEnabled);
