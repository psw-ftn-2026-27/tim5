using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Notifications.Contracts;
using Notifications.Infrastructure.Persistence;
using Notifications.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Notifications.Tests.Integration;

public class NotificationsContractTests : BaseIntegrationTest
{
    public NotificationsContractTests(NotificationsApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Sending_through_the_contract_stores_an_unread_notification_for_the_recipient()
    {
        using var scope = Factory.Services.CreateScope();
        var notificationsApi = scope.ServiceProvider.GetRequiredService<INotificationsApi>();
        using var arrangeContext = Factory.CreateContext<NotificationsDbContext>();
        var countBefore = arrangeContext.Notifications.Count(notification => notification.RecipientId == WellKnownUsers.SecondExplorer);

        await notificationsApi.SendAsync(WellKnownUsers.SecondExplorer, NotificationType.Payment, "Uplata na novčanik", "Na vaš novčanik je uplaćeno 200 AC.", "/payment/wallet");

        using var assertContext = Factory.CreateContext<NotificationsDbContext>();
        var stored = assertContext.Notifications.Where(notification => notification.RecipientId == WellKnownUsers.SecondExplorer).ToList();
        stored.Should().HaveCount(countBefore + 1);
        var sent = stored.Single(notification => notification.Text == "Na vaš novčanik je uplaćeno 200 AC.");
        sent.Type.Should().Be(Domain.Notifications.NotificationType.Payment);
        sent.Title.Should().Be("Uplata na novčanik");
        sent.Link.Should().Be("/payment/wallet");
        sent.IsRead.Should().BeFalse();
    }

    [Fact]
    public async Task Sending_a_type_the_recipient_disabled_stores_nothing_and_completes()
    {
        using var scope = Factory.Services.CreateScope();
        var notificationsApi = scope.ServiceProvider.GetRequiredService<INotificationsApi>();
        var recipientId = NotificationPreferencesSeed.ExplorersWithClubDisabled.UserId;
        using var arrangeContext = Factory.CreateContext<NotificationsDbContext>();
        var countBefore = arrangeContext.Notifications.Count(notification => notification.RecipientId == recipientId);

        await notificationsApi.SendAsync(recipientId, NotificationType.Club, "Poziv u klub", "Pozvani ste u klub Ljubitelji Petrovaradina.", null);

        using var assertContext = Factory.CreateContext<NotificationsDbContext>();
        assertContext.Notifications.Count(notification => notification.RecipientId == recipientId).Should().Be(countBefore);
    }
}
