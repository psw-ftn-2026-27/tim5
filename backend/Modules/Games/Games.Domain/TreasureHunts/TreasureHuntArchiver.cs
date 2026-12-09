using Games.Domain.TreasureHuntAttempts;
using Shared.Domain.Exceptions;

namespace Games.Domain.TreasureHunts;

public static class TreasureHuntArchiver
{
    // A retired hunt's started attempts may still be finished, so the hunt is archived only once none is started.
    public static void Archive(TreasureHunt hunt, IReadOnlyList<TreasureHuntAttempt> startedAttempts)
    {
        if (startedAttempts.Any(attempt => attempt.Status == AttemptStatus.Started))
        {
            throw new DomainException("A treasure hunt with a started attempt cannot be archived.");
        }

        hunt.Archive();
    }
}
