using Exploration.Tests.Integration.Seeds;
using Games.Domain.TreasureHuntAttempts;
using Games.Domain.TreasureHunts;
using Identity.Tests.Integration.Seeds;

namespace Games.Tests.Integration.Seeds;

// The city center players bought that paid hunt; every player started their hunt at its quiz.
internal static class TreasureHuntAttemptSeed
{
    // Started far in the future, so its deadline does not pass during a test run.
    public static readonly TreasureHuntAttempt PlayerWithAStartedCityCenterAttempt =
        TreasureHuntSeed.PublishedCityCenterHunt.Start(
            Guid.Parse("00000000-0000-0000-0009-000000000001"),
            TreasureHuntSeed.PublishedCityCenterHunt.Quiz!.Location,
            new DateTime(2030, 1, 9, 9, 0, 0, DateTimeKind.Utc));

    // Its deadline has passed and its expiry job has not run yet.
    public static readonly TreasureHuntAttempt PlayerWithAStartedCityCenterAttemptPastItsDeadline =
        TreasureHuntSeed.PublishedCityCenterHunt.Start(
            Guid.Parse("00000000-0000-0000-0009-000000000002"),
            TreasureHuntSeed.PublishedCityCenterHunt.Quiz!.Location,
            new DateTime(2026, 11, 23, 10, 0, 0, DateTimeKind.Utc));

    // The quiz is active. Its player also has an active and a fulfilled goal (PlayerProgressSeed).
    public static readonly TreasureHuntAttempt PlayerWithAStartedKarlovciAttempt =
        TreasureHuntSeed.PublishedKarlovciHunt.Start(
            Guid.Parse("00000000-0000-0000-0009-00000000000e"),
            TreasureHuntSeed.PublishedKarlovciHunt.Quiz!.Location,
            new DateTime(2030, 1, 14, 9, 0, 0, DateTimeKind.Utc));

    // The galleries attempts below that are still started were played far in the future, so the deadline of their
    // active challenge does not pass during a test run. Completing one during a test run therefore gives it a shorter
    // duration than every completed attempt.

    // Both entrance points are discovered, so the exit, the last challenge, is active. Its player is at the galleries.
    public static readonly TreasureHuntAttempt TouristOnFortressWithAGalleriesAttemptInItsLastChallenge;

    // The entrance is active and only its point far from the galleries is discovered. Its player is at the galleries.
    public static readonly TreasureHuntAttempt FortressBuyerWithAGalleriesAttemptWithOneEntrancePointDiscovered;

    // The entrance is active and nothing is discovered. Its player is at the Danube park, far from every hidden point.
    public static readonly TreasureHuntAttempt TouristOnOldTownWithAGalleriesAttemptInItsFirstChallenge;

    // Completed at 12:15, 2 h 15 min after it was started.
    public static readonly TreasureHuntAttempt PlayerWithACompletedGalleriesAttempt;

    // The city center hunt's treasure reached by the player at the Danube park, who also has a started galleries attempt.
    public static readonly TreasureHuntAttempt TouristOnOldTownWithACompletedCityCenterAttempt;

    // Completed at 11:30, 1 h 30 min after it was started, so it is faster than the attempt above. Its player is a
    // seeded Identity user, so the leaderboard shows a username for it.
    public static readonly TreasureHuntAttempt PlayerWithAFasterCompletedGalleriesAttempt;

    // Completed at 13:00, 3 h after it was started, so it is third on the galleries leaderboard.
    public static readonly TreasureHuntAttempt PlayerWithTheThirdCompletedGalleriesAttempt;

    public static readonly TreasureHuntAttempt PlayerWithAnInterruptedGalleriesAttempt;

    // The museum hunt's completed attempts, stored out of order of their durations.
    public static readonly TreasureHuntAttempt PlayerWhoCompletedTheMuseumHuntInThreeHours;
    public static readonly TreasureHuntAttempt PlayerWhoCompletedTheMuseumHuntInOneHour;
    public static readonly TreasureHuntAttempt PlayerWhoCompletedTheMuseumHuntInTwoHours;
    public static readonly TreasureHuntAttempt PlayerWhoCompletedTheMuseumHuntInFourHours;
    public static readonly TreasureHuntAttempt PlayerWithAnInterruptedMuseumAttempt;

    // Badges of the archived bridge hunt: the gold one for 1 h, the silver one for 1 h 30 min.
    public static readonly TreasureHuntAttempt PlayerWithAGoldBadgeOnTheBridgeHunt;
    public static readonly TreasureHuntAttempt PlayerWithASilverBadgeOnTheBridgeHunt;

    static TreasureHuntAttemptSeed()
    {
        var hunt = TreasureHuntSeed.PublishedGalleriesHunt;
        var entrance = hunt.LocationChallenges[0];
        var exit = hunt.LocationChallenges[1];

        TouristOnFortressWithAGalleriesAttemptInItsLastChallenge = hunt.Start(
            TouristPositionSeed.TouristOnFortressAtGalleries.UserId,
            hunt.Quiz!.Location,
            new DateTime(2030, 1, 10, 9, 0, 0, DateTimeKind.Utc));
        TouristOnFortressWithAGalleriesAttemptInItsLastChallenge.SolveQuiz(
            hunt.AreaRadiusOf(1, 20), new DateTime(2030, 1, 10, 9, 30, 0, DateTimeKind.Utc));
        TouristOnFortressWithAGalleriesAttemptInItsLastChallenge.DiscoverPoint(
            entrance.HiddenPoints[0].Id, entrance.HiddenPoints.Count, hunt.AreaRadiusOf(2, 20), new DateTime(2030, 1, 10, 10, 0, 0, DateTimeKind.Utc));
        TouristOnFortressWithAGalleriesAttemptInItsLastChallenge.DiscoverPoint(
            entrance.HiddenPoints[1].Id, entrance.HiddenPoints.Count, hunt.AreaRadiusOf(2, 20), new DateTime(2030, 1, 10, 10, 30, 0, DateTimeKind.Utc));

        FortressBuyerWithAGalleriesAttemptWithOneEntrancePointDiscovered = hunt.Start(
            TouristPositionSeed.FortressBuyerWhoAbandonedAtGalleries.UserId,
            hunt.Quiz!.Location,
            new DateTime(2030, 1, 10, 9, 0, 0, DateTimeKind.Utc));
        FortressBuyerWithAGalleriesAttemptWithOneEntrancePointDiscovered.SolveQuiz(
            hunt.AreaRadiusOf(1, 20), new DateTime(2030, 1, 10, 9, 30, 0, DateTimeKind.Utc));
        FortressBuyerWithAGalleriesAttemptWithOneEntrancePointDiscovered.DiscoverPoint(
            entrance.HiddenPoints[1].Id, entrance.HiddenPoints.Count, hunt.AreaRadiusOf(2, 20), new DateTime(2030, 1, 10, 10, 0, 0, DateTimeKind.Utc));

        TouristOnOldTownWithAGalleriesAttemptInItsFirstChallenge = hunt.Start(
            TouristPositionSeed.TouristOnOldTownAtDanubePark.UserId,
            hunt.Quiz!.Location,
            new DateTime(2030, 1, 10, 9, 0, 0, DateTimeKind.Utc));
        TouristOnOldTownWithAGalleriesAttemptInItsFirstChallenge.SolveQuiz(
            hunt.AreaRadiusOf(1, 20), new DateTime(2030, 1, 10, 9, 30, 0, DateTimeKind.Utc));

        PlayerWithACompletedGalleriesAttempt = hunt.Start(
            Guid.Parse("00000000-0000-0000-0009-000000000003"),
            hunt.Quiz!.Location,
            new DateTime(2026, 11, 25, 10, 0, 0, DateTimeKind.Utc));
        PlayerWithACompletedGalleriesAttempt.SolveQuiz(
            hunt.AreaRadiusOf(1, 20), new DateTime(2026, 11, 25, 10, 30, 0, DateTimeKind.Utc));
        PlayerWithACompletedGalleriesAttempt.DiscoverPoint(
            entrance.HiddenPoints[0].Id, entrance.HiddenPoints.Count, hunt.AreaRadiusOf(2, 20), new DateTime(2026, 11, 25, 11, 0, 0, DateTimeKind.Utc));
        PlayerWithACompletedGalleriesAttempt.DiscoverPoint(
            entrance.HiddenPoints[1].Id, entrance.HiddenPoints.Count, hunt.AreaRadiusOf(2, 20), new DateTime(2026, 11, 25, 11, 30, 0, DateTimeKind.Utc));
        PlayerWithACompletedGalleriesAttempt.DiscoverPoint(
            exit.HiddenPoints[0].Id, exit.HiddenPoints.Count, null, new DateTime(2026, 11, 25, 12, 15, 0, DateTimeKind.Utc));

        var cityCenterHunt = TreasureHuntSeed.PublishedCityCenterHunt;
        TouristOnOldTownWithACompletedCityCenterAttempt = cityCenterHunt.Start(
            TouristPositionSeed.TouristOnOldTownAtDanubePark.UserId,
            cityCenterHunt.Quiz!.Location,
            new DateTime(2026, 11, 20, 10, 0, 0, DateTimeKind.Utc));
        TouristOnOldTownWithACompletedCityCenterAttempt.SolveQuiz(
            cityCenterHunt.AreaRadiusOf(1, 20), new DateTime(2026, 11, 20, 10, 15, 0, DateTimeKind.Utc));
        TouristOnOldTownWithACompletedCityCenterAttempt.DiscoverPoint(
            cityCenterHunt.LocationChallenges[0].HiddenPoints[0].Id, cityCenterHunt.LocationChallenges[0].HiddenPoints.Count,
            cityCenterHunt.AreaRadiusOf(2, 20), new DateTime(2026, 11, 20, 10, 45, 0, DateTimeKind.Utc));
        TouristOnOldTownWithACompletedCityCenterAttempt.DiscoverPoint(
            cityCenterHunt.LocationChallenges[1].HiddenPoints[0].Id, cityCenterHunt.LocationChallenges[1].HiddenPoints.Count,
            null, new DateTime(2026, 11, 20, 11, 30, 0, DateTimeKind.Utc));

        PlayerWithAFasterCompletedGalleriesAttempt = hunt.Start(
            UserSeed.ExplorerWithDeposit.Id,
            hunt.Quiz!.Location,
            new DateTime(2026, 11, 26, 10, 0, 0, DateTimeKind.Utc));
        PlayerWithAFasterCompletedGalleriesAttempt.SolveQuiz(
            hunt.AreaRadiusOf(1, 20), new DateTime(2026, 11, 26, 10, 15, 0, DateTimeKind.Utc));
        PlayerWithAFasterCompletedGalleriesAttempt.DiscoverPoint(
            entrance.HiddenPoints[0].Id, entrance.HiddenPoints.Count, hunt.AreaRadiusOf(2, 20), new DateTime(2026, 11, 26, 10, 30, 0, DateTimeKind.Utc));
        PlayerWithAFasterCompletedGalleriesAttempt.DiscoverPoint(
            entrance.HiddenPoints[1].Id, entrance.HiddenPoints.Count, hunt.AreaRadiusOf(2, 20), new DateTime(2026, 11, 26, 10, 45, 0, DateTimeKind.Utc));
        PlayerWithAFasterCompletedGalleriesAttempt.DiscoverPoint(
            exit.HiddenPoints[0].Id, exit.HiddenPoints.Count, null, new DateTime(2026, 11, 26, 11, 30, 0, DateTimeKind.Utc));

        PlayerWithTheThirdCompletedGalleriesAttempt = hunt.Start(
            Guid.Parse("00000000-0000-0000-0009-00000000000d"),
            hunt.Quiz!.Location,
            new DateTime(2026, 11, 24, 10, 0, 0, DateTimeKind.Utc));
        PlayerWithTheThirdCompletedGalleriesAttempt.SolveQuiz(
            hunt.AreaRadiusOf(1, 20), new DateTime(2026, 11, 24, 10, 30, 0, DateTimeKind.Utc));
        PlayerWithTheThirdCompletedGalleriesAttempt.DiscoverPoint(
            entrance.HiddenPoints[0].Id, entrance.HiddenPoints.Count, hunt.AreaRadiusOf(2, 20), new DateTime(2026, 11, 24, 11, 0, 0, DateTimeKind.Utc));
        PlayerWithTheThirdCompletedGalleriesAttempt.DiscoverPoint(
            entrance.HiddenPoints[1].Id, entrance.HiddenPoints.Count, hunt.AreaRadiusOf(2, 20), new DateTime(2026, 11, 24, 11, 30, 0, DateTimeKind.Utc));
        PlayerWithTheThirdCompletedGalleriesAttempt.DiscoverPoint(
            exit.HiddenPoints[0].Id, exit.HiddenPoints.Count, null, new DateTime(2026, 11, 24, 13, 0, 0, DateTimeKind.Utc));

        PlayerWithAnInterruptedGalleriesAttempt = hunt.Start(
            Guid.Parse("00000000-0000-0000-0009-000000000005"),
            hunt.Quiz!.Location,
            new DateTime(2026, 11, 26, 10, 0, 0, DateTimeKind.Utc));
        PlayerWithAnInterruptedGalleriesAttempt.Abandon();

        var museumHunt = TreasureHuntSeed.RetiredMuseumHunt;
        var museumHall = museumHunt.LocationChallenges[0];
        var museumGarden = museumHunt.LocationChallenges[1];

        PlayerWhoCompletedTheMuseumHuntInThreeHours = museumHunt.Start(
            Guid.Parse("00000000-0000-0000-0009-000000000006"),
            museumHunt.Quiz!.Location,
            new DateTime(2026, 11, 27, 9, 0, 0, DateTimeKind.Utc));
        PlayerWhoCompletedTheMuseumHuntInThreeHours.SolveQuiz(
            museumHunt.AreaRadiusOf(1, 20), new DateTime(2026, 11, 27, 9, 30, 0, DateTimeKind.Utc));
        PlayerWhoCompletedTheMuseumHuntInThreeHours.DiscoverPoint(
            museumHall.HiddenPoints[0].Id, museumHall.HiddenPoints.Count, museumHunt.AreaRadiusOf(2, 20), new DateTime(2026, 11, 27, 10, 0, 0, DateTimeKind.Utc));
        PlayerWhoCompletedTheMuseumHuntInThreeHours.DiscoverPoint(
            museumGarden.HiddenPoints[0].Id, museumGarden.HiddenPoints.Count, null, new DateTime(2026, 11, 27, 12, 0, 0, DateTimeKind.Utc));

        PlayerWhoCompletedTheMuseumHuntInOneHour = museumHunt.Start(
            Guid.Parse("00000000-0000-0000-0009-000000000007"),
            museumHunt.Quiz!.Location,
            new DateTime(2026, 11, 27, 9, 0, 0, DateTimeKind.Utc));
        PlayerWhoCompletedTheMuseumHuntInOneHour.SolveQuiz(
            museumHunt.AreaRadiusOf(1, 20), new DateTime(2026, 11, 27, 9, 15, 0, DateTimeKind.Utc));
        PlayerWhoCompletedTheMuseumHuntInOneHour.DiscoverPoint(
            museumHall.HiddenPoints[0].Id, museumHall.HiddenPoints.Count, museumHunt.AreaRadiusOf(2, 20), new DateTime(2026, 11, 27, 9, 30, 0, DateTimeKind.Utc));
        PlayerWhoCompletedTheMuseumHuntInOneHour.DiscoverPoint(
            museumGarden.HiddenPoints[0].Id, museumGarden.HiddenPoints.Count, null, new DateTime(2026, 11, 27, 10, 0, 0, DateTimeKind.Utc));

        PlayerWhoCompletedTheMuseumHuntInTwoHours = museumHunt.Start(
            Guid.Parse("00000000-0000-0000-0009-000000000008"),
            museumHunt.Quiz!.Location,
            new DateTime(2026, 11, 27, 9, 0, 0, DateTimeKind.Utc));
        PlayerWhoCompletedTheMuseumHuntInTwoHours.SolveQuiz(
            museumHunt.AreaRadiusOf(1, 20), new DateTime(2026, 11, 27, 9, 30, 0, DateTimeKind.Utc));
        PlayerWhoCompletedTheMuseumHuntInTwoHours.DiscoverPoint(
            museumHall.HiddenPoints[0].Id, museumHall.HiddenPoints.Count, museumHunt.AreaRadiusOf(2, 20), new DateTime(2026, 11, 27, 10, 0, 0, DateTimeKind.Utc));
        PlayerWhoCompletedTheMuseumHuntInTwoHours.DiscoverPoint(
            museumGarden.HiddenPoints[0].Id, museumGarden.HiddenPoints.Count, null, new DateTime(2026, 11, 27, 11, 0, 0, DateTimeKind.Utc));

        PlayerWhoCompletedTheMuseumHuntInFourHours = museumHunt.Start(
            Guid.Parse("00000000-0000-0000-0009-00000000000c"),
            museumHunt.Quiz!.Location,
            new DateTime(2026, 11, 27, 9, 0, 0, DateTimeKind.Utc));
        PlayerWhoCompletedTheMuseumHuntInFourHours.SolveQuiz(
            museumHunt.AreaRadiusOf(1, 20), new DateTime(2026, 11, 27, 9, 30, 0, DateTimeKind.Utc));
        PlayerWhoCompletedTheMuseumHuntInFourHours.DiscoverPoint(
            museumHall.HiddenPoints[0].Id, museumHall.HiddenPoints.Count, museumHunt.AreaRadiusOf(2, 20), new DateTime(2026, 11, 27, 10, 0, 0, DateTimeKind.Utc));
        PlayerWhoCompletedTheMuseumHuntInFourHours.DiscoverPoint(
            museumGarden.HiddenPoints[0].Id, museumGarden.HiddenPoints.Count, null, new DateTime(2026, 11, 27, 13, 0, 0, DateTimeKind.Utc));

        PlayerWithAnInterruptedMuseumAttempt = museumHunt.Start(
            Guid.Parse("00000000-0000-0000-0009-000000000009"),
            museumHunt.Quiz!.Location,
            new DateTime(2026, 11, 27, 9, 0, 0, DateTimeKind.Utc));
        PlayerWithAnInterruptedMuseumAttempt.Abandon();

        museumHunt.Retire();

        var bridgeHunt = TreasureHuntSeed.ArchivedBridgeHunt;
        var bridgePillar = bridgeHunt.LocationChallenges[0];
        var bridgeTower = bridgeHunt.LocationChallenges[1];

        PlayerWithAGoldBadgeOnTheBridgeHunt = bridgeHunt.Start(
            Guid.Parse("00000000-0000-0000-0009-00000000000a"),
            bridgeHunt.Quiz!.Location,
            new DateTime(2026, 11, 28, 9, 0, 0, DateTimeKind.Utc));
        PlayerWithAGoldBadgeOnTheBridgeHunt.SolveQuiz(
            bridgeHunt.AreaRadiusOf(1, 20), new DateTime(2026, 11, 28, 9, 15, 0, DateTimeKind.Utc));
        PlayerWithAGoldBadgeOnTheBridgeHunt.DiscoverPoint(
            bridgePillar.HiddenPoints[0].Id, bridgePillar.HiddenPoints.Count, bridgeHunt.AreaRadiusOf(2, 20), new DateTime(2026, 11, 28, 9, 30, 0, DateTimeKind.Utc));
        PlayerWithAGoldBadgeOnTheBridgeHunt.DiscoverPoint(
            bridgeTower.HiddenPoints[0].Id, bridgeTower.HiddenPoints.Count, null, new DateTime(2026, 11, 28, 10, 0, 0, DateTimeKind.Utc));

        PlayerWithASilverBadgeOnTheBridgeHunt = bridgeHunt.Start(
            Guid.Parse("00000000-0000-0000-0009-00000000000b"),
            bridgeHunt.Quiz!.Location,
            new DateTime(2026, 11, 28, 9, 0, 0, DateTimeKind.Utc));
        PlayerWithASilverBadgeOnTheBridgeHunt.SolveQuiz(
            bridgeHunt.AreaRadiusOf(1, 20), new DateTime(2026, 11, 28, 9, 30, 0, DateTimeKind.Utc));
        PlayerWithASilverBadgeOnTheBridgeHunt.DiscoverPoint(
            bridgePillar.HiddenPoints[0].Id, bridgePillar.HiddenPoints.Count, bridgeHunt.AreaRadiusOf(2, 20), new DateTime(2026, 11, 28, 10, 0, 0, DateTimeKind.Utc));
        PlayerWithASilverBadgeOnTheBridgeHunt.DiscoverPoint(
            bridgeTower.HiddenPoints[0].Id, bridgeTower.HiddenPoints.Count, null, new DateTime(2026, 11, 28, 10, 30, 0, DateTimeKind.Utc));

        bridgeHunt.Retire();
        TreasureHuntArchiver.Archive(
            bridgeHunt,
            [PlayerWithAGoldBadgeOnTheBridgeHunt, PlayerWithASilverBadgeOnTheBridgeHunt],
            new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc));
    }

    public static TreasureHuntAttempt[] All =>
    [
        PlayerWithAStartedCityCenterAttempt,
        PlayerWithAStartedCityCenterAttemptPastItsDeadline,
        PlayerWithAStartedKarlovciAttempt,
        TouristOnFortressWithAGalleriesAttemptInItsLastChallenge,
        FortressBuyerWithAGalleriesAttemptWithOneEntrancePointDiscovered,
        TouristOnOldTownWithAGalleriesAttemptInItsFirstChallenge,
        PlayerWithACompletedGalleriesAttempt,
        TouristOnOldTownWithACompletedCityCenterAttempt,
        PlayerWithAFasterCompletedGalleriesAttempt,
        PlayerWithTheThirdCompletedGalleriesAttempt,
        PlayerWithAnInterruptedGalleriesAttempt,
        PlayerWhoCompletedTheMuseumHuntInThreeHours,
        PlayerWhoCompletedTheMuseumHuntInOneHour,
        PlayerWhoCompletedTheMuseumHuntInTwoHours,
        PlayerWhoCompletedTheMuseumHuntInFourHours,
        PlayerWithAnInterruptedMuseumAttempt,
        PlayerWithAGoldBadgeOnTheBridgeHunt,
        PlayerWithASilverBadgeOnTheBridgeHunt
    ];
}
