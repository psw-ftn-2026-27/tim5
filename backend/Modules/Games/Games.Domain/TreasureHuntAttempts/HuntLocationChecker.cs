using Games.Domain.PlayerProgresses;
using Games.Domain.Quizzes;
using Games.Domain.TreasureHunts;
using Shared.Domain.Exceptions;

namespace Games.Domain.TreasureHuntAttempts;

public static class HuntLocationChecker
{
    public const string XpSource = "treasure hunt";

    private const double DiscoveryDistanceInMeters = 5;

    // Only the points of the active challenge can be discovered, in any order. The hunt's status is not checked,
    // so an attempt started before the hunt was retired can still be finished. The location challenges earn no XP:
    // the player's progress earns the hunt's XP once, at the moment the attempt is completed.
    public static void Check(
        TreasureHunt hunt,
        TreasureHuntAttempt attempt,
        PlayerProgress progress,
        Location position,
        double extraMeters,
        DateTime now)
    {
        var activeChallenge = hunt.LocationChallenges.FirstOrDefault(challenge => challenge.OrderNumber == attempt.SolvedChallengeCount);
        if (activeChallenge is null)
        {
            throw new DomainException("Solve the quiz of the treasure hunt before searching for its hidden points.");
        }

        var discoveredPoint = activeChallenge.HiddenPoints.FirstOrDefault(point =>
            !attempt.DiscoveredPointIds.Contains(point.Id)
            && position.DistanceTo(point.Location) <= DiscoveryDistanceInMeters);
        if (discoveredPoint is null)
        {
            throw new DomainException("You are not at a hidden point of the active challenge.");
        }

        double? nextAreaRadius = activeChallenge.OrderNumber == hunt.LocationChallenges.Count
            ? null
            : hunt.AreaRadiusOf(activeChallenge.OrderNumber + 1, extraMeters);

        attempt.DiscoverPoint(discoveredPoint.Id, activeChallenge.HiddenPoints.Count, nextAreaRadius, now);
        if (attempt.Status == AttemptStatus.Completed)
        {
            progress.EarnXp(XpSource, hunt.Id, hunt.Xp, now);
        }
    }
}
