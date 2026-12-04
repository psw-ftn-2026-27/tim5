using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Notifications.Application.NotificationPreferences;
using Notifications.Domain.Notifications;
using Notifications.Infrastructure.Persistence;
using Notifications.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Notifications.Tests.Integration.NotificationPreferences;

public class NotificationPreferencesCommandTests : BaseIntegrationTest
{
    public NotificationPreferencesCommandTests(NotificationsApiFactory factory) : base(factory) { }

    [Fact]
    public async Task User_saves_their_preferences_for_the_first_time()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        using var arrangeContext = Factory.CreateContext<NotificationsDbContext>();
        var preferencesCountBefore = arrangeContext.NotificationPreferences.Count();

        var response = await client.PutAsJsonAsync("/api/notifications/preferences/mine", new NotificationPreferencesInputDto([NotificationType.Club]), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<NotificationsDbContext>();
        assertContext.NotificationPreferences.Count().Should().Be(preferencesCountBefore + 1);
        assertContext.NotificationPreferences.Single(preferences => preferences.UserId == WellKnownUsers.SecondExplorer)
            .DisabledTypes.Should().BeEquivalentTo([NotificationType.Club]);
    }

    [Fact]
    public async Task User_changes_their_preferences_and_other_users_preferences_stay_the_same()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var othersPreferences = NotificationPreferencesSeed.AdministratorsWithAnnouncementDisabled;
        using var arrangeContext = Factory.CreateContext<NotificationsDbContext>();
        var preferencesCountBefore = arrangeContext.NotificationPreferences.Count();

        var response = await client.PutAsJsonAsync("/api/notifications/preferences/mine", new NotificationPreferencesInputDto([NotificationType.Payment, NotificationType.Challenge]), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<NotificationsDbContext>();
        assertContext.NotificationPreferences.Count().Should().Be(preferencesCountBefore);
        assertContext.NotificationPreferences.Single(preferences => preferences.Id == NotificationPreferencesSeed.ExplorersWithClubDisabled.Id)
            .DisabledTypes.Should().BeEquivalentTo([NotificationType.Payment, NotificationType.Challenge]);
        assertContext.NotificationPreferences.Single(preferences => preferences.Id == othersPreferences.Id)
            .DisabledTypes.Should().BeEquivalentTo(othersPreferences.DisabledTypes);
    }

    [Fact]
    public async Task Anonymous_user_cannot_save_preferences()
    {
        var client = Factory.CreateClient();

        var response = await client.PutAsJsonAsync("/api/notifications/preferences/mine", new NotificationPreferencesInputDto([NotificationType.Club]), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
