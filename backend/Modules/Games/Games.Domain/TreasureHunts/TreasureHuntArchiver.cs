using Games.Domain.TreasureHuntAttempts;
using Shared.Domain.Exceptions;

namespace Games.Domain.TreasureHunts;

public static class TreasureHuntArchiver
{
    // A retired hunt's started attempts may still be finished, so the hunt is archived only once none is started.
    // From then on its leaderboard no longer changes, so the attempts on its podium get the badges for their places.
    public static void Archive(TreasureHunt hunt, IReadOnlyList<TreasureHuntAttempt> attempts, DateTime now)
    {
        if (attempts.Any(attempt => attempt.Status == AttemptStatus.Started))
        {
            throw new DomainException("A treasure hunt with a started attempt cannot be archived.");
        }

        hunt.Archive();

        var podium = TreasureHuntLeaderboard.SelectPodium(attempts);
        for (var i = 0; i < podium.Count; i++)
        {
            podium[i].AwardBadge(i + 1, now);
        }
    }
}
