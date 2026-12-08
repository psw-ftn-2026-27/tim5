using System.Net;
using FluentAssertions;
using Xunit;

namespace Notifications.Tests.Integration;

public class NotificationHubTests : BaseIntegrationTest
{
    public NotificationHubTests(NotificationsApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Anonymous_user_cannot_connect_to_the_notifications_hub()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync("/hubs/notifications/negotiate?negotiateVersion=1", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
