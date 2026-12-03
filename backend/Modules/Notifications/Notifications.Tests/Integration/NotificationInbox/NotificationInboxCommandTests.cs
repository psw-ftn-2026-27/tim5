using System.Net;
using FluentAssertions;
using Notifications.Infrastructure.Persistence;
using Notifications.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Notifications.Tests.Integration.NotificationInbox;

public class NotificationInboxCommandTests : BaseIntegrationTest
{
    public NotificationInboxCommandTests(NotificationsApiFactory factory) : base(factory) { }

    [Fact]
    public async Task User_marks_their_notification_as_read()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync($"/api/notifications/{NotificationSeed.ExplorersUnreadDeposit.Id}/read", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<NotificationsDbContext>();
        assertContext.Notifications.Single(notification => notification.Id == NotificationSeed.ExplorersUnreadDeposit.Id)
            .IsRead.Should().BeTrue();
    }

    [Fact]
    public async Task User_cannot_mark_someone_elses_notification_as_read_and_it_stays_unread()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.PostAsync($"/api/notifications/{NotificationSeed.ExplorersUnreadDeposit.Id}/read", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<NotificationsDbContext>();
        assertContext.Notifications.Single(notification => notification.Id == NotificationSeed.ExplorersUnreadDeposit.Id)
            .IsRead.Should().BeFalse();
    }

    [Fact]
    public async Task Unknown_notification_cannot_be_marked_as_read()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<NotificationsDbContext>();
        var unreadCountBefore = arrangeContext.Notifications.Count(notification => !notification.IsRead);

        var response = await client.PostAsync($"/api/notifications/{Guid.NewGuid()}/read", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<NotificationsDbContext>();
        assertContext.Notifications.Count(notification => !notification.IsRead).Should().Be(unreadCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_mark_a_notification_as_read()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/notifications/{NotificationSeed.ExplorersUnreadDeposit.Id}/read", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task User_marks_all_their_notifications_as_read_and_others_stay_unread()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync("/api/notifications/mine/read", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<NotificationsDbContext>();
        assertContext.Notifications.Where(notification => notification.RecipientId == WellKnownUsers.Explorer)
            .Should().OnlyContain(notification => notification.IsRead);
        assertContext.Notifications.Single(notification => notification.Id == NotificationSeed.SecondExplorersUnreadChallenge.Id)
            .IsRead.Should().BeFalse();
    }

    [Fact]
    public async Task Anonymous_user_cannot_mark_all_notifications_as_read()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync("/api/notifications/mine/read", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task User_deletes_their_notification()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.DeleteAsync($"/api/notifications/{NotificationSeed.ExplorersUnreadDeposit.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<NotificationsDbContext>();
        assertContext.Notifications.Any(notification => notification.Id == NotificationSeed.ExplorersUnreadDeposit.Id)
            .Should().BeFalse();
    }

    [Fact]
    public async Task User_cannot_delete_someone_elses_notification_and_it_stays()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.DeleteAsync($"/api/notifications/{NotificationSeed.ExplorersUnreadDeposit.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<NotificationsDbContext>();
        assertContext.Notifications.Any(notification => notification.Id == NotificationSeed.ExplorersUnreadDeposit.Id)
            .Should().BeTrue();
    }

    [Fact]
    public async Task Anonymous_user_cannot_delete_a_notification()
    {
        var client = Factory.CreateClient();

        var response = await client.DeleteAsync($"/api/notifications/{NotificationSeed.ExplorersUnreadDeposit.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
