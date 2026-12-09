using Games.Domain.TreasureHuntAttempts;

namespace Games.Tests.Integration.Seeds;

// Both players bought the paid city center hunt and started it at its quiz.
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

    public static TreasureHuntAttempt[] All => [PlayerWithAStartedCityCenterAttempt, PlayerWithAStartedCityCenterAttemptPastItsDeadline];
}
