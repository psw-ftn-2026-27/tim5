using FluentAssertions;
using Notifications.Domain.Notifications;
using Shared.Tests;
using Xunit;

namespace Notifications.Tests.Unit.Notifications;

public class NotificationDeliveryTests
{
    private static Notification? Deliver(Domain.NotificationPreferences.NotificationPreferences? preferences, NotificationType type) =>
        NotificationDelivery.Create(preferences, WellKnownUsers.Explorer, type, "Poziv u klub", "Pozvani ste u klub Planinari Fruške gore.", "/social/clubs");

    [Theory]
    [InlineData(NotificationType.Payment)]
    [InlineData(NotificationType.Club)]
    [InlineData(NotificationType.Announcement)]
    [InlineData(NotificationType.Challenge)]
    public void User_without_preferences_receives_a_notification_of_every_type(NotificationType type)
    {
        var notification = Deliver(null, type);

        notification.Should().NotBeNull();
        notification!.Type.Should().Be(type);
    }

    [Fact]
    public void Notification_of_a_disabled_type_is_not_created()
    {
        var preferences = new Domain.NotificationPreferences.NotificationPreferences(WellKnownUsers.Explorer, [NotificationType.Club]);

        var notification = Deliver(preferences, NotificationType.Club);

        notification.Should().BeNull();
    }

    [Fact]
    public void Notification_of_an_enabled_type_is_created_for_the_recipient()
    {
        var preferences = new Domain.NotificationPreferences.NotificationPreferences(WellKnownUsers.Explorer, [NotificationType.Club]);

        var notification = Deliver(preferences, NotificationType.Payment);

        notification.Should().NotBeNull();
        notification!.RecipientId.Should().Be(WellKnownUsers.Explorer);
        notification.Type.Should().Be(NotificationType.Payment);
        notification.IsRead.Should().BeFalse();
    }
}
