using System.Net.Http.Json;
using FluentAssertions;
using Notifications.Application.NotificationPreferences;
using Notifications.Domain.Notifications;
using Shared.Tests;
using Xunit;

namespace Notifications.Tests.Integration.NotificationPreferences;

public class NotificationPreferencesQueryTests : BaseIntegrationTest
{
    public NotificationPreferencesQueryTests(NotificationsApiFactory factory) : base(factory) { }

    [Fact]
    public async Task User_without_preferences_sees_every_type_enabled()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var expected = Enum.GetValues<NotificationType>().Select(type => new NotificationTypePreferenceDto(type, true));

        var preferences = await client.GetFromJsonAsync<List<NotificationTypePreferenceDto>>("/api/notifications/preferences/mine", JsonOptions);

        preferences.Should().BeEquivalentTo(expected);
    }
}
