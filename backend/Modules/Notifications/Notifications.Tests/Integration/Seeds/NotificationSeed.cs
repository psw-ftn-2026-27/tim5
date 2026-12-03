using Notifications.Domain.Notifications;
using Shared.Tests;

namespace Notifications.Tests.Integration.Seeds;

internal static class NotificationSeed
{
    public static readonly Notification ExplorersUnreadDeposit = new(WellKnownUsers.Explorer, NotificationType.Payment, "Uplata na novčanik", "Na vaš novčanik je uplaćeno 150 AC.", "/payment/wallet", new DateTime(2026, 11, 20, 10, 0, 0, DateTimeKind.Utc));
    public static readonly Notification ExplorersUnreadAnnouncement = new(WellKnownUsers.Explorer, NotificationType.Announcement, "Nova tura u gradu", "Objavljena je nova tura kroz centar Novog Sada.", null, new DateTime(2026, 11, 22, 9, 30, 0, DateTimeKind.Utc));
    public static readonly Notification ExplorersReadClubInvitation;
    public static readonly Notification SecondExplorersUnreadChallenge = new(WellKnownUsers.SecondExplorer, NotificationType.Challenge, "Novi izazov", "U blizini je aktivan novi izazov pronalaženja lokacije.", null, new DateTime(2026, 11, 23, 8, 0, 0, DateTimeKind.Utc));

    static NotificationSeed()
    {
        ExplorersReadClubInvitation = new(WellKnownUsers.Explorer, NotificationType.Club, "Poziv u klub", "Pozvani ste u klub Planinari Fruške gore.", null, new DateTime(2026, 11, 21, 18, 15, 0, DateTimeKind.Utc));
        ExplorersReadClubInvitation.MarkAsRead(WellKnownUsers.Explorer);
    }

    public static Notification[] All => [ExplorersUnreadDeposit, ExplorersUnreadAnnouncement, ExplorersReadClubInvitation, SecondExplorersUnreadChallenge];
}
