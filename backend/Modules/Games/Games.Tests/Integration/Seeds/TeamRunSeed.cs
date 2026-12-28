using Games.Domain.TeamRuns;

namespace Games.Tests.Integration.Seeds;

// The runs come from starting the two running galleries races of HuntRaceSeed here, at their start times.
internal static class TeamRunSeed
{
    // The quiz is active for both teams of the running race.
    public static readonly TeamRun WolvesRunWithTheQuizActive;
    public static readonly TeamRun BearsRunWithTheQuizActive;

    // The falcons solved every step and reached the treasure at 10:40; the owls solved only the quiz, at 10:20.
    public static readonly TeamRun FalconsRunThatReachedTheTreasure;
    public static readonly TeamRun OwlsRunWithOnlyTheQuizSolved;

    static TeamRunSeed()
    {
        var hunt = TreasureHuntSeed.PublishedGalleriesHunt;
        var entrance = hunt.LocationChallenges[0];
        var exit = hunt.LocationChallenges[1];

        var runningRaceRuns = RaceStarter.Start(
            HuntRaceSeed.RunningGalleriesRace, hunt, HuntRaceSeed.RunningGalleriesRace.Schedule.StartsAt);
        WolvesRunWithTheQuizActive = runningRaceRuns[0];
        BearsRunWithTheQuizActive = runningRaceRuns[1];

        var finishedRaceRuns = RaceStarter.Start(
            HuntRaceSeed.GalleriesRaceWhoseTimeIsUp, hunt, HuntRaceSeed.GalleriesRaceWhoseTimeIsUp.Schedule.StartsAt);
        FalconsRunThatReachedTheTreasure = finishedRaceRuns[0];
        OwlsRunWithOnlyTheQuizSolved = finishedRaceRuns[1];

        var falconsCaptainId = FalconsRunThatReachedTheTreasure.MemberIds[0];
        var falconsMemberId = FalconsRunThatReachedTheTreasure.MemberIds[1];
        FalconsRunThatReachedTheTreasure.SolveQuiz(
            falconsCaptainId, hunt.AreaRadiusOf(1, 20), new DateTime(2026, 12, 19, 10, 10, 0, DateTimeKind.Utc));
        FalconsRunThatReachedTheTreasure.DiscoverPoint(
            falconsCaptainId, entrance.HiddenPoints[0].Id, entrance.HiddenPoints.Count, hunt.AreaRadiusOf(2, 20),
            new DateTime(2026, 12, 19, 10, 20, 0, DateTimeKind.Utc));
        FalconsRunThatReachedTheTreasure.DiscoverPoint(
            falconsMemberId, entrance.HiddenPoints[1].Id, entrance.HiddenPoints.Count, hunt.AreaRadiusOf(2, 20),
            new DateTime(2026, 12, 19, 10, 30, 0, DateTimeKind.Utc));
        FalconsRunThatReachedTheTreasure.DiscoverPoint(
            falconsMemberId, exit.HiddenPoints[0].Id, exit.HiddenPoints.Count, null,
            new DateTime(2026, 12, 19, 10, 40, 0, DateTimeKind.Utc));

        OwlsRunWithOnlyTheQuizSolved.SolveQuiz(
            OwlsRunWithOnlyTheQuizSolved.MemberIds[0], hunt.AreaRadiusOf(1, 20), new DateTime(2026, 12, 19, 10, 20, 0, DateTimeKind.Utc));
    }

    public static TeamRun[] All =>
    [
        WolvesRunWithTheQuizActive,
        BearsRunWithTheQuizActive,
        FalconsRunThatReachedTheTreasure,
        OwlsRunWithOnlyTheQuizSolved
    ];
}
