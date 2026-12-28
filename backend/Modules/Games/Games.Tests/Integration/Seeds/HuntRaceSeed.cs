using Games.Domain.HuntRaces;

namespace Games.Tests.Integration.Seeds;

// Scheduled far in the future, so its start does not pass during a test run.
internal static class HuntRaceSeed
{
    // On the city center hunt, from 10:00 to 12:00.
    public static readonly HuntRace ScheduledCityCenterRace = RaceScheduler.Schedule(
        TreasureHuntSeed.PublishedCityCenterHunt,
        [],
        "Prolećna trka centra",
        new RaceSchedule(new DateTime(2030, 4, 1, 10, 0, 0, DateTimeKind.Utc), 120),
        6,
        new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc));

    public static HuntRace[] All => [ScheduledCityCenterRace];
}
