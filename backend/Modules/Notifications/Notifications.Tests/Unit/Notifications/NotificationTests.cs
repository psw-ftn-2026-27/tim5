using FluentAssertions;
using Notifications.Domain.Notifications;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Notifications.Tests.Unit.Notifications;

public class NotificationTests
{
    private static readonly DateTime CreatedAt = new(2026, 11, 20, 10, 0, 0, DateTimeKind.Utc);

    private static Notification CreateNotification(string title, string text, string? link) =>
        new(WellKnownUsers.Explorer, NotificationType.Payment, title, text, link, CreatedAt);

    private static Notification CreateNotification() =>
        CreateNotification("Uplata na novčanik", "Na vaš novčanik je uplaćeno 150 AC.", "/payment/wallet");

    [Fact]
    public void New_notification_is_unread()
    {
        var notification = CreateNotification();

        notification.IsRead.Should().BeFalse();
    }

    [Theory]
    [InlineData("", "Na vaš novčanik je uplaćeno 150 AC.")]
    [InlineData("   ", "Na vaš novčanik je uplaćeno 150 AC.")]
    [InlineData("Uplata na novčanik", "")]
    [InlineData("Uplata na novčanik", "   ")]
    public void Notification_without_a_title_or_text_cannot_be_created(string title, string text)
    {
        var create = () => CreateNotification(title, text, null);

        create.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData("payment/wallet")]
    [InlineData("https://example.com/wallet")]
    [InlineData("//example.com/wallet")]
    [InlineData("")]
    public void Notification_link_must_lead_to_a_page_of_the_platform(string link)
    {
        var create = () => CreateNotification("Uplata na novčanik", "Na vaš novčanik je uplaćeno 150 AC.", link);

        create.Should().Throw<DomainException>();
    }

    [Fact]
    public void Already_read_notification_stays_read()
    {
        var notification = CreateNotification();
        notification.MarkAsRead(WellKnownUsers.Explorer);

        notification.MarkAsRead(WellKnownUsers.Explorer);

        notification.IsRead.Should().BeTrue();
    }

    [Fact]
    public void Another_user_cannot_mark_someone_elses_notification_as_read()
    {
        var notification = CreateNotification();

        var markAsRead = () => notification.MarkAsRead(WellKnownUsers.SecondExplorer);

        markAsRead.Should().Throw<DomainException>();
        notification.IsRead.Should().BeFalse();
    }

    [Fact]
    public void Another_user_cannot_delete_someone_elses_notification()
    {
        var notification = CreateNotification();

        var delete = () => notification.Delete(WellKnownUsers.SecondExplorer);

        delete.Should().Throw<DomainException>();
    }
}
