using Games.Domain.HuntRaces;
using Shared.Tests;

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

    // On the city center hunt, a month after the race above. Its only team, the lions, has the explorer as captain
    // and only member.
    public static readonly HuntRace CityCenterRaceWithTheLionsTeam = RaceScheduler.Schedule(
        TreasureHuntSeed.PublishedCityCenterHunt,
        [],
        "Majska trka centra",
        new RaceSchedule(new DateTime(2030, 5, 1, 10, 0, 0, DateTimeKind.Utc), 120),
        4,
        new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc));

    // The galleries races do not overlap the galleries race RaceSchedulingCommandTests schedules on June 1.
    public static readonly HuntRace SpringGalleriesRace = RaceScheduler.Schedule(
        TreasureHuntSeed.PublishedGalleriesHunt,
        [],
        "Prolećna trka galerija",
        new RaceSchedule(new DateTime(2030, 4, 1, 10, 0, 0, DateTimeKind.Utc), 120),
        4,
        new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc));

    public static readonly HuntRace MayGalleriesRace = RaceScheduler.Schedule(
        TreasureHuntSeed.PublishedGalleriesHunt,
        [],
        "Majska trka galerija",
        new RaceSchedule(new DateTime(2030, 5, 1, 10, 0, 0, DateTimeKind.Utc), 120),
        4,
        new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc));

    public static readonly HuntRace CancelledGalleriesRace = RaceScheduler.Schedule(
        TreasureHuntSeed.PublishedGalleriesHunt,
        [],
        "Otkazana trka galerija",
        new RaceSchedule(new DateTime(2030, 6, 5, 10, 0, 0, DateTimeKind.Utc), 120),
        4,
        new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc));

    // Its two teams of four members fill it, so no player can enter it.
    public static readonly HuntRace FullGalleriesRace = RaceScheduler.Schedule(
        TreasureHuntSeed.PublishedGalleriesHunt,
        [],
        "Popunjena trka galerija",
        new RaceSchedule(new DateTime(2030, 6, 15, 10, 0, 0, DateTimeKind.Utc), 120),
        2,
        new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc));

    // Starts in September, after the spring and summer races above.
    public static readonly HuntRace AutumnGalleriesRace = RaceScheduler.Schedule(
        TreasureHuntSeed.PublishedGalleriesHunt,
        [],
        "Jesenja trka galerija",
        new RaceSchedule(new DateTime(2030, 9, 1, 10, 0, 0, DateTimeKind.Utc), 120),
        4,
        new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc));

    // On the Karlovci hunt, far from the city.
    public static readonly HuntRace KarlovciRace = RaceScheduler.Schedule(
        TreasureHuntSeed.PublishedKarlovciHunt,
        [],
        "Majska trka Karlovaca",
        new RaceSchedule(new DateTime(2030, 5, 1, 10, 0, 0, DateTimeKind.Utc), 120),
        4,
        new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc));

    static HuntRaceSeed()
    {
        CityCenterRaceWithTheLionsTeam.RegisterTeam(
            WellKnownUsers.Explorer, "Lavovi", new DateTime(2026, 12, 2, 9, 0, 0, DateTimeKind.Utc));

        CancelledGalleriesRace.Cancel();

        FullGalleriesRace.RegisterTeam(
            Guid.Parse("00000000-0000-0000-000a-000000000001"), "Sokolovi", new DateTime(2026, 12, 2, 9, 0, 0, DateTimeKind.Utc));
        FullGalleriesRace.JoinTeam(
            FullGalleriesRace.Teams[0].Code, Guid.Parse("00000000-0000-0000-000a-000000000002"), new DateTime(2026, 12, 2, 9, 10, 0, DateTimeKind.Utc));
        FullGalleriesRace.JoinTeam(
            FullGalleriesRace.Teams[0].Code, Guid.Parse("00000000-0000-0000-000a-000000000003"), new DateTime(2026, 12, 2, 9, 20, 0, DateTimeKind.Utc));
        FullGalleriesRace.JoinTeam(
            FullGalleriesRace.Teams[0].Code, Guid.Parse("00000000-0000-0000-000a-000000000004"), new DateTime(2026, 12, 2, 9, 30, 0, DateTimeKind.Utc));
        FullGalleriesRace.RegisterTeam(
            Guid.Parse("00000000-0000-0000-000a-000000000005"), "Jastrebovi", new DateTime(2026, 12, 2, 10, 0, 0, DateTimeKind.Utc));
        FullGalleriesRace.JoinTeam(
            FullGalleriesRace.Teams[1].Code, Guid.Parse("00000000-0000-0000-000a-000000000006"), new DateTime(2026, 12, 2, 10, 10, 0, DateTimeKind.Utc));
        FullGalleriesRace.JoinTeam(
            FullGalleriesRace.Teams[1].Code, Guid.Parse("00000000-0000-0000-000a-000000000007"), new DateTime(2026, 12, 2, 10, 20, 0, DateTimeKind.Utc));
        FullGalleriesRace.JoinTeam(
            FullGalleriesRace.Teams[1].Code, Guid.Parse("00000000-0000-0000-000a-000000000008"), new DateTime(2026, 12, 2, 10, 30, 0, DateTimeKind.Utc));
    }

    public static HuntRace[] All =>
    [
        ScheduledCityCenterRace,
        CityCenterRaceWithTheLionsTeam,
        MayGalleriesRace,
        SpringGalleriesRace,
        CancelledGalleriesRace,
        FullGalleriesRace,
        AutumnGalleriesRace,
        KarlovciRace
    ];
}
