using Exploration.Tests.Integration.Seeds;
using Games.Domain.LocationChallengeActivations;
using Games.Domain.PlayerProgresses;
using Games.Domain.TreasureHuntAttempts;
using Shared.Tests;

namespace Games.Tests.Integration.Seeds;

internal static class PlayerProgressSeed
{
    // 80 XP from two location challenges, below the Istraživač threshold, and one active goal to collect exactly the XP
    // of the galleries lookout challenge. Completing that challenge or the galleries hunt fulfils the goal and crosses
    // only that threshold.
    public static readonly PlayerProgress TouristOnFortressCloseToATitleWithAnActiveGoal = new(TouristPositionSeed.TouristOnFortressAtGalleries.UserId);

    // 140 XP in total, so the second gain crossed the Istraživač threshold.
    public static readonly PlayerProgress ExplorerWithThreeLocationChallengeGains;

    // One XP goal whose deadline has passed and whose expiry job has not run yet.
    public static readonly PlayerProgress PlayerWithAnActiveGoalPastItsDeadline = new(Guid.Parse("00000000-0000-0000-0006-000000000001"));

    // Five active goals with deadlines far in the future, so no goal can be added.
    public static readonly PlayerProgress PlayerWithFiveActiveGoals = new(Guid.Parse("00000000-0000-0000-0006-000000000002"));

    // One active XP goal, one fulfilled XP goal and one expired location challenge goal.
    public static readonly PlayerProgress PlayerWithActiveFulfilledAndExpiredGoals = new(Guid.Parse("00000000-0000-0000-0006-000000000003"));

    // An active XP goal due after their started Karlovci attempt, and an XP goal that a location challenge fulfilled.
    public static readonly PlayerProgress PlayerWithAnActiveAndAFulfilledGoalAndAStartedHunt = new(TreasureHuntAttemptSeed.PlayerWithAStartedKarlovciAttempt.UserId);

    // 110 XP from two location challenges, which crossed the Istraživač threshold, and then the galleries hunt's XP
    // at the moment their attempt was completed, which crossed the Tragač threshold.
    public static readonly PlayerProgress PlayerWhoCompletedTheGalleriesHunt = new(TreasureHuntAttemptSeed.PlayerWithACompletedGalleriesAttempt.UserId);

    static PlayerProgressSeed()
    {
        TouristOnFortressCloseToATitleWithAnActiveGoal.EarnXp(
            LocationChecker.XpSource,
            LocationChallengeSeed.PublishedDanubeQuayHuntWithOnePoint.Id,
            LocationChallengeSeed.PublishedDanubeQuayHuntWithOnePoint.Xp,
            new DateTime(2026, 11, 15, 10, 0, 0, DateTimeKind.Utc));
        TouristOnFortressCloseToATitleWithAnActiveGoal.EarnXp(
            LocationChecker.XpSource,
            LocationChallengeSeed.PublishedFortressGalleriesHuntWithTwoPoints.Id,
            LocationChallengeSeed.PublishedFortressGalleriesHuntWithTwoPoints.Xp,
            new DateTime(2026, 11, 16, 10, 0, 0, DateTimeKind.Utc));
        TouristOnFortressCloseToATitleWithAnActiveGoal.SetGoal(
            GoalType.CollectXp,
            LocationChallengeSeed.PublishedGalleriesLookoutHuntWithOnePoint.Xp,
            new DateTime(2030, 1, 1, 12, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 11, 23, 12, 0, 0, DateTimeKind.Utc));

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

        PlayerWithAnActiveGoalPastItsDeadline.SetGoal(
            GoalType.CollectXp,
            200,
            new DateTime(2026, 11, 30, 12, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 11, 23, 12, 0, 0, DateTimeKind.Utc));

        PlayerWithFiveActiveGoals.SetGoal(GoalType.CollectXp, 100, new DateTime(2030, 1, 1, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 23, 12, 0, 0, DateTimeKind.Utc));
        PlayerWithFiveActiveGoals.SetGoal(GoalType.CollectXp, 200, new DateTime(2030, 1, 1, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 23, 12, 0, 0, DateTimeKind.Utc));
        PlayerWithFiveActiveGoals.SetGoal(GoalType.CollectXp, 300, new DateTime(2030, 1, 1, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 23, 12, 0, 0, DateTimeKind.Utc));
        PlayerWithFiveActiveGoals.SetGoal(GoalType.SolveLocationChallenges, 1, new DateTime(2030, 1, 1, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 23, 12, 0, 0, DateTimeKind.Utc));
        PlayerWithFiveActiveGoals.SetGoal(GoalType.SolveLocationChallenges, 2, new DateTime(2030, 1, 1, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 23, 12, 0, 0, DateTimeKind.Utc));

        PlayerWithActiveFulfilledAndExpiredGoals.SetGoal(
            GoalType.CollectXp,
            50,
            new DateTime(2026, 11, 10, 12, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 11, 1, 12, 0, 0, DateTimeKind.Utc));
        PlayerWithActiveFulfilledAndExpiredGoals.EarnXp(
            LocationChecker.XpSource,
            LocationChallengeSeed.PublishedGalleriesPassageHuntWithTwoPoints.Id,
            LocationChallengeSeed.PublishedGalleriesPassageHuntWithTwoPoints.Xp,
            new DateTime(2026, 11, 2, 12, 0, 0, DateTimeKind.Utc));
        PlayerWithActiveFulfilledAndExpiredGoals.SetGoal(
            GoalType.SolveLocationChallenges,
            3,
            new DateTime(2026, 11, 15, 12, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 11, 5, 12, 0, 0, DateTimeKind.Utc));
        PlayerWithActiveFulfilledAndExpiredGoals.ExpireGoal(
            PlayerWithActiveFulfilledAndExpiredGoals.Goals[1].Id,
            new DateTime(2026, 11, 15, 12, 0, 5, DateTimeKind.Utc));
        PlayerWithActiveFulfilledAndExpiredGoals.SetGoal(
            GoalType.CollectXp,
            1000,
            new DateTime(2030, 1, 1, 12, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 11, 20, 12, 0, 0, DateTimeKind.Utc));
        PlayerWithAnActiveAndAFulfilledGoalAndAStartedHunt.SetGoal(
            GoalType.CollectXp,
            200,
            new DateTime(2030, 1, 20, 12, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 11, 23, 12, 0, 0, DateTimeKind.Utc));
        PlayerWithAnActiveAndAFulfilledGoalAndAStartedHunt.SetGoal(
            GoalType.CollectXp,
            10,
            new DateTime(2030, 1, 5, 12, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 11, 23, 12, 0, 0, DateTimeKind.Utc));
        PlayerWithAnActiveAndAFulfilledGoalAndAStartedHunt.EarnXp(
            LocationChecker.XpSource,
            LocationChallengeSeed.PublishedDanubeQuayHuntWithOnePoint.Id,
            LocationChallengeSeed.PublishedDanubeQuayHuntWithOnePoint.Xp,
            new DateTime(2026, 11, 24, 12, 0, 0, DateTimeKind.Utc));

        PlayerWhoCompletedTheGalleriesHunt.EarnXp(
            LocationChecker.XpSource,
            LocationChallengeSeed.PublishedFortressGalleriesHuntWithTwoPoints.Id,
            LocationChallengeSeed.PublishedFortressGalleriesHuntWithTwoPoints.Xp,
            new DateTime(2026, 11, 20, 10, 0, 0, DateTimeKind.Utc));
        PlayerWhoCompletedTheGalleriesHunt.EarnXp(
            LocationChecker.XpSource,
            LocationChallengeSeed.PublishedGalleriesPassageHuntWithTwoPoints.Id,
            LocationChallengeSeed.PublishedGalleriesPassageHuntWithTwoPoints.Xp,
            new DateTime(2026, 11, 21, 10, 0, 0, DateTimeKind.Utc));
        PlayerWhoCompletedTheGalleriesHunt.EarnXp(
            HuntLocationChecker.XpSource,
            TreasureHuntSeed.PublishedGalleriesHunt.Id,
            TreasureHuntSeed.PublishedGalleriesHunt.Xp,
            TreasureHuntAttemptSeed.PlayerWithACompletedGalleriesAttempt.CompletedAt!.Value);
    }

    public static PlayerProgress[] All =>
    [
        TouristOnFortressCloseToATitleWithAnActiveGoal,
        ExplorerWithThreeLocationChallengeGains,
        PlayerWithAnActiveGoalPastItsDeadline,
        PlayerWithFiveActiveGoals,
        PlayerWithActiveFulfilledAndExpiredGoals,
        PlayerWithAnActiveAndAFulfilledGoalAndAStartedHunt,
        PlayerWhoCompletedTheGalleriesHunt
    ];
}
