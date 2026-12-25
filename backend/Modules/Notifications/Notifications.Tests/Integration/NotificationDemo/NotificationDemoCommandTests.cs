using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Notifications.Application.NotificationDemo;
using Notifications.Domain.Notifications;
using Notifications.Infrastructure.Persistence;
using Shared.Tests;
using Xunit;

namespace Notifications.Tests.Integration.NotificationDemo;

public class NotificationDemoCommandTests : BaseIntegrationTest
{
    public NotificationDemoCommandTests(NotificationsApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Administrator_sends_a_demo_notification_to_themselves_and_an_announcement_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        using var arrangeContext = Factory.CreateContext<NotificationsDbContext>();
        var countBefore = arrangeContext.Notifications.Count(notification => notification.RecipientId == WellKnownUsers.Administrator);

        var response = await client.PostAsJsonAsync("/api/notifications/demo", new NotificationDemoInputDto(WellKnownUsers.Administrator, "Obaveštenja stižu uživo."), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<NotificationsDbContext>();
        var stored = assertContext.Notifications.Where(notification => notification.RecipientId == WellKnownUsers.Administrator).ToList();
        stored.Should().HaveCount(countBefore + 1);
        stored.Single(notification => notification.Text == "Obaveštenja stižu uživo.").Type.Should().Be(NotificationType.Announcement);
    }

    [Fact]
    public async Task A_demo_notification_without_text_is_rejected_and_nothing_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        using var arrangeContext = Factory.CreateContext<NotificationsDbContext>();
        var countBefore = arrangeContext.Notifications.Count();

        var response = await client.PostAsJsonAsync("/api/notifications/demo", new NotificationDemoInputDto(WellKnownUsers.Administrator, " "), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<NotificationsDbContext>();
        assertContext.Notifications.Count().Should().Be(countBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_send_a_demo_notification()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/notifications/demo", new NotificationDemoInputDto(WellKnownUsers.Explorer, "Obaveštenja stižu uživo."), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_send_a_demo_notification()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsJsonAsync("/api/notifications/demo", new NotificationDemoInputDto(WellKnownUsers.Explorer, "Obaveštenja stižu uživo."), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
