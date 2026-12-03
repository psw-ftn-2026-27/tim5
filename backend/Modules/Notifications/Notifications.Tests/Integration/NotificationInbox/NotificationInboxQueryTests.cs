using System.Net.Http.Json;
using FluentAssertions;
using Notifications.Application.NotificationInbox;
using Notifications.Tests.Integration.Seeds;
using Shared.Domain;
using Shared.Tests;
using Xunit;

namespace Notifications.Tests.Integration.NotificationInbox;

public class NotificationInboxQueryTests : BaseIntegrationTest
{
    public NotificationInboxQueryTests(NotificationsApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Unread_count_counts_only_the_users_unread_notifications()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var expected = NotificationSeed.All
            .Count(notification => notification.RecipientId == WellKnownUsers.Explorer && !notification.IsRead);

        var count = await client.GetFromJsonAsync<int>("/api/notifications/mine/unread-count", JsonOptions);

        count.Should().Be(expected);
    }

    [Fact]
    public async Task User_sees_only_their_notifications_newest_first()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var expectedIds = NotificationSeed.All
            .Where(notification => notification.RecipientId == WellKnownUsers.Explorer)
            .OrderByDescending(notification => notification.CreatedAt)
            .Select(notification => notification.Id);

        var notifications = await client.GetFromJsonAsync<PageResult<NotificationDto>>("/api/notifications/mine?pageSize=100", JsonOptions);

        notifications!.Items.Select(notification => notification.Id).Should().Equal(expectedIds);
        notifications.TotalCount.Should().Be(expectedIds.Count());
    }
}
