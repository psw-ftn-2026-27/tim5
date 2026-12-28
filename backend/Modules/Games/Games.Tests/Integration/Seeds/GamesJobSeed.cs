using Games.Application.RacePlaying;
using Games.Application.TreasureHuntPlaying;
using Shared.Domain.Jobs;

namespace Games.Tests.Integration.Seeds;

// The expiry jobs of the seeded started attempts, each scheduled for the attempt's deadline,
// and the start and finish jobs of the races that tests cancel or finish.
internal static class GamesJobSeed
{
    public static readonly ScheduledJob StartedCityCenterAttemptExpiry = new(
        TreasureHuntAttemptExpiryJobHandler.AttemptExpiryKind,
        TreasureHuntAttemptSeed.PlayerWithAStartedCityCenterAttempt.Id,
        TreasureHuntAttemptSeed.PlayerWithAStartedCityCenterAttempt.ExpiresAt,
        "920001");

    public static readonly ScheduledJob CityCenterAttemptPastItsDeadlineExpiry = new(
        TreasureHuntAttemptExpiryJobHandler.AttemptExpiryKind,
        TreasureHuntAttemptSeed.PlayerWithAStartedCityCenterAttemptPastItsDeadline.Id,
        TreasureHuntAttemptSeed.PlayerWithAStartedCityCenterAttemptPastItsDeadline.ExpiresAt,
        "920002");

    // Each solved challenge moved it to the attempt's new deadline.
    public static readonly ScheduledJob GalleriesAttemptInItsLastChallengeExpiry = new(
        TreasureHuntAttemptExpiryJobHandler.AttemptExpiryKind,
        TreasureHuntAttemptSeed.TouristOnFortressWithAGalleriesAttemptInItsLastChallenge.Id,
        TreasureHuntAttemptSeed.TouristOnFortressWithAGalleriesAttemptInItsLastChallenge.ExpiresAt,
        "920003");

    public static readonly ScheduledJob GalleriesAttemptWithOneEntrancePointDiscoveredExpiry = new(
        TreasureHuntAttemptExpiryJobHandler.AttemptExpiryKind,
        TreasureHuntAttemptSeed.FortressBuyerWithAGalleriesAttemptWithOneEntrancePointDiscovered.Id,
        TreasureHuntAttemptSeed.FortressBuyerWithAGalleriesAttemptWithOneEntrancePointDiscovered.ExpiresAt,
        "920004");

    public static readonly ScheduledJob GalleriesAttemptInItsFirstChallengeExpiry = new(
        TreasureHuntAttemptExpiryJobHandler.AttemptExpiryKind,
        TreasureHuntAttemptSeed.TouristOnOldTownWithAGalleriesAttemptInItsFirstChallenge.Id,
        TreasureHuntAttemptSeed.TouristOnOldTownWithAGalleriesAttemptInItsFirstChallenge.ExpiresAt,
        "920005");

    public static readonly ScheduledJob ScheduledCityCenterRaceStart = new(
        RaceStartJobHandler.RaceStartKind,
        HuntRaceSeed.ScheduledCityCenterRace.Id,
        HuntRaceSeed.ScheduledCityCenterRace.Schedule.StartsAt,
        "920006");

    public static readonly ScheduledJob ScheduledCityCenterRaceFinish = new(
        RaceFinishJobHandler.RaceFinishKind,
        HuntRaceSeed.ScheduledCityCenterRace.Id,
        HuntRaceSeed.ScheduledCityCenterRace.Schedule.EndsAt,
        "920007");

    public static readonly ScheduledJob RunningGalleriesRaceFinish = new(
        RaceFinishJobHandler.RaceFinishKind,
        HuntRaceSeed.RunningGalleriesRace.Id,
        HuntRaceSeed.RunningGalleriesRace.Schedule.EndsAt,
        "920008");

    public static readonly ScheduledJob GalleriesRaceWhoseTimeIsUpFinish = new(
        RaceFinishJobHandler.RaceFinishKind,
        HuntRaceSeed.GalleriesRaceWhoseTimeIsUp.Id,
        HuntRaceSeed.GalleriesRaceWhoseTimeIsUp.Schedule.EndsAt,
        "920009");

    public static ScheduledJob[] All =>
    [
        StartedCityCenterAttemptExpiry,
        CityCenterAttemptPastItsDeadlineExpiry,
        GalleriesAttemptInItsLastChallengeExpiry,
        GalleriesAttemptWithOneEntrancePointDiscoveredExpiry,
        GalleriesAttemptInItsFirstChallengeExpiry,
        ScheduledCityCenterRaceStart,
        ScheduledCityCenterRaceFinish,
        RunningGalleriesRaceFinish,
        GalleriesRaceWhoseTimeIsUpFinish
    ];
}
