using Notifications.Domain.Notifications;
using Shared.Tests;

namespace Notifications.Tests.Integration.Seeds;

// The aggregate's name is qualified because, inside Notifications.Tests.Integration, the simple
// name NotificationPreferences means the test folder's namespace.
// SecondExplorer has no preferences on purpose, so every type is enabled for them.
internal static class NotificationPreferencesSeed
{
    public static readonly Domain.NotificationPreferences.NotificationPreferences ExplorersWithClubDisabled = new(WellKnownUsers.Explorer, [NotificationType.Club]);
    public static readonly Domain.NotificationPreferences.NotificationPreferences AdministratorsWithAnnouncementDisabled = new(WellKnownUsers.Administrator, [NotificationType.Announcement]);

    public static Domain.NotificationPreferences.NotificationPreferences[] All => [ExplorersWithClubDisabled, AdministratorsWithAnnouncementDisabled];
}
