using Games.Domain.Quizzes;
using Games.Domain.TreasureHunts;
using Shared.Domain.Exceptions;

namespace Games.Domain.TreasureHuntAttempts;

public static class TreasureHuntStarter
{
    // Whether the user may play the hunt is Payment's answer, so it comes in as canAccess.
    // An interrupted attempt does not stand in the way, so the user can start again after it.
    public static TreasureHuntAttempt Start(
        TreasureHunt hunt,
        IReadOnlyList<TreasureHuntAttempt> userAttempts,
        bool canAccess,
        Guid userId,
        Location userPosition,
        DateTime now)
    {
        if (!canAccess)
        {
            throw new DomainException("Buy the treasure hunt before starting it.");
        }
        if (userAttempts.Any(attempt => attempt.Status == AttemptStatus.Started))
        {
            throw new DomainException("You have already started this treasure hunt.");
        }
        if (userAttempts.Any(attempt => attempt.Status == AttemptStatus.Completed))
        {
            throw new DomainException("You have already completed this treasure hunt.");
        }

        return hunt.Start(userId, userPosition, now);
    }
}
