using Exploration.Tests.Integration.Seeds;
using Games.Domain.LocationChallengeActivations;
using Games.Domain.PlayerProgresses;
using Shared.Tests;

namespace Games.Tests.Integration.Seeds;

internal static class PlayerProgressSeed
{
    // Created by the location check that discovered the first point of the galleries passage hunt.
    public static readonly PlayerProgress TouristOnFortressWithoutXp = new(TouristPositionSeed.TouristOnFortressAtGalleries.UserId);

    // 140 XP in total, so the second gain crossed the Istraživač threshold.
    public static readonly PlayerProgress ExplorerWithThreeLocationChallengeGains;

    static PlayerProgressSeed()
    {
        ExplorerWithThreeLocationChallengeGains = new PlayerProgress(WellKnownUsers.Explorer);
        ExplorerWithThreeLocationChallengeGains.EarnXp(
            LocationChecker.XpSource,
            LocationChallengeSeed.PublishedDanubeQuayHuntWithOnePoint.Id,
            LocationChallengeSeed.PublishedDanubeQuayHuntWithOnePoint.Xp,
            new DateTime(2026, 11, 20, 10, 0, 0, DateTimeKind.Utc));
        ExplorerWithThreeLocationChallengeGains.EarnXp(
            LocationChecker.XpSource,
            LocationChallengeSeed.PublishedFortressGalleriesHuntWithTwoPoints.Id,
            LocationChallengeSeed.PublishedFortressGalleriesHuntWithTwoPoints.Xp,
            new DateTime(2026, 11, 21, 10, 0, 0, DateTimeKind.Utc));
        ExplorerWithThreeLocationChallengeGains.EarnXp(
            LocationChecker.XpSource,
            LocationChallengeSeed.PublishedGalleriesPassageHuntWithTwoPoints.Id,
            LocationChallengeSeed.PublishedGalleriesPassageHuntWithTwoPoints.Xp,
            new DateTime(2026, 11, 22, 10, 0, 0, DateTimeKind.Utc));
    }

    public static PlayerProgress[] All => [TouristOnFortressWithoutXp, ExplorerWithThreeLocationChallengeGains];
}
