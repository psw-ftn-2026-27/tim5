using Games.Domain.HuntRaces;
using Games.Domain.Quizzes;
using Games.Domain.TreasureHuntAttempts;
using Games.Domain.TreasureHunts;
using Shared.Domain.Exceptions;

namespace Games.Domain.TeamRuns;

public static class RaceLocationChecker
{
    // The discovered point is decided by the same rules as in a solo attempt. No XP is earned here:
    // RaceFinisher adds the hunt's XP once the race finishes.
    public static void Check(
        TreasureHunt hunt,
        HuntRace race,
        TeamRun run,
        Guid userId,
        Location position,
        double extraMeters,
        DateTime now)
    {
        if (race.Status != RaceStatus.Running)
        {
            throw new DomainException("Steps can be solved only while the race is running.");
        }

        var discovery = HuntLocationChecker.FindDiscovery(hunt, run.SolvedChallengeCount, run.DiscoveredPointIds, position, extraMeters);

        run.DiscoverPoint(userId, discovery.PointId, discovery.PointCount, discovery.NextAreaRadius, now);
    }
}
