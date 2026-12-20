using FluentAssertions;
using Notifications.Domain.Notifications;
using Shared.Tests;
using Xunit;

namespace Notifications.Tests.Unit.NotificationPreferences;

// The aggregate's name is qualified because, inside this namespace, the simple name
// NotificationPreferences means the test folder's namespace.
public class NotificationPreferencesTests
{
    [Fact]
    public void Disabled_type_is_remembered_only_once()
    {
        var preferences = new Domain.NotificationPreferences.NotificationPreferences(WellKnownUsers.Explorer, []);

        preferences.ChangeDisabledTypes([NotificationType.Club, NotificationType.Club, NotificationType.Payment]);

        preferences.DisabledTypes.Should().BeEquivalentTo([NotificationType.Club, NotificationType.Payment]);
    }
}
