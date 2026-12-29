using Games.Domain.PlayerProgresses;
using Games.Domain.Quizzes;
using Games.Domain.TreasureHunts;
using Shared.Domain.Exceptions;

namespace Games.Domain.TreasureHuntAttempts;

public static class HuntLocationChecker
{
    public const string XpSource = "treasure hunt";

    private const double DiscoveryDistanceInMeters = 5;

    // The hunt's status is not checked, so an attempt started before the hunt was retired can still be finished.
    // The location challenges earn no XP: the player's progress earns the hunt's XP once, at the moment the attempt
    // is completed. Returns what that XP changed in the progress; the change is empty while the attempt is not completed.
    public static ProgressChange Check(
        TreasureHunt hunt,
        TreasureHuntAttempt attempt,
        PlayerProgress progress,
        Location position,
        double extraMeters,
        DateTime now)
    {
        var discovery = FindDiscovery(hunt, attempt.SolvedChallengeCount, attempt.DiscoveredPointIds, position, extraMeters);

        attempt.DiscoverPoint(discovery.PointId, discovery.PointCount, discovery.NextAreaRadius, now);
        if (attempt.Status != AttemptStatus.Completed)
        {
            return ProgressChange.Empty(progress.UserId);
        }

        return progress.EarnXp(XpSource, hunt.Id, hunt.Xp, now);
    }

    // Shared by the solo attempt and a race team's run, which solve the hunt's steps by the same rules.
    // Only the points of the active challenge can be discovered, in any order. The next area radius is empty
    // when the active challenge is the last one.
    internal static PointDiscovery FindDiscovery(
        TreasureHunt hunt,
        int solvedChallengeCount,
        IReadOnlyList<Guid> discoveredPointIds,
        Location position,
        double extraMeters)
    {
        var activeChallenge = hunt.LocationChallenges.FirstOrDefault(challenge => challenge.OrderNumber == solvedChallengeCount);
        if (activeChallenge is null)
        {
            throw new DomainException("Solve the quiz of the treasure hunt before searching for its hidden points.");
        }

        var discoveredPoint = activeChallenge.HiddenPoints.FirstOrDefault(point =>
            !discoveredPointIds.Contains(point.Id)
            && position.DistanceTo(point.Location) <= DiscoveryDistanceInMeters);
        if (discoveredPoint is null)
        {
            throw new DomainException("You are not at a hidden point of the active challenge.");
        }

        double? nextAreaRadius = activeChallenge.OrderNumber == hunt.LocationChallenges.Count
            ? null
            : hunt.AreaRadiusOf(activeChallenge.OrderNumber + 1, extraMeters);

        return new PointDiscovery(discoveredPoint.Id, activeChallenge.HiddenPoints.Count, nextAreaRadius);
    }
}
