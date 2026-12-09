using Exploration.Tests.Integration.Seeds;
using Games.Domain.TreasureHuntAttempts;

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

    // The galleries attempts below that are still started were played far in the future, so the deadline of their
    // active challenge does not pass during a test run.

    // Both entrance points are discovered, so the exit, the last challenge, is active. Its player is at the galleries.
    public static readonly TreasureHuntAttempt TouristOnFortressWithAGalleriesAttemptInItsLastChallenge;

    // The entrance is active and only its point far from the galleries is discovered. Its player is at the galleries.
    public static readonly TreasureHuntAttempt FortressBuyerWithAGalleriesAttemptWithOneEntrancePointDiscovered;

    // The entrance is active and nothing is discovered. Its player is at the Danube park, far from every hidden point.
    public static readonly TreasureHuntAttempt TouristOnOldTownWithAGalleriesAttemptInItsFirstChallenge;

    // Completed at 12:15, 2 h 15 min after it was started.
    public static readonly TreasureHuntAttempt PlayerWithACompletedGalleriesAttempt;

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
    }

    public static TreasureHuntAttempt[] All =>
    [
        PlayerWithAStartedCityCenterAttempt,
        PlayerWithAStartedCityCenterAttemptPastItsDeadline,
        TouristOnFortressWithAGalleriesAttemptInItsLastChallenge,
        FortressBuyerWithAGalleriesAttemptWithOneEntrancePointDiscovered,
        TouristOnOldTownWithAGalleriesAttemptInItsFirstChallenge,
        PlayerWithACompletedGalleriesAttempt
    ];
}
