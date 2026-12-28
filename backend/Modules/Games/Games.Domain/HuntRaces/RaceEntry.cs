using Games.Domain.TreasureHuntAttempts;
using Shared.Domain.Exceptions;

namespace Games.Domain.HuntRaces;

// Entering a race also depends on the player's solo attempts of the race's hunt, which are separate aggregates.
public static class RaceEntry
{
    // userAttempts are the player's attempts of the race's hunt.
    public static void Register(
        HuntRace race,
        IReadOnlyList<TreasureHuntAttempt> userAttempts,
        Guid userId,
        string name,
        DateTime now)
    {
        EnsureHuntNotCompleted(userAttempts);

        race.RegisterTeam(userId, name, now);
        InterruptStartedAttempt(userAttempts);
    }

    public static void Join(
        HuntRace race,
        IReadOnlyList<TreasureHuntAttempt> userAttempts,
        Guid userId,
        string code,
        DateTime now)
    {
        EnsureHuntNotCompleted(userAttempts);

        race.JoinTeam(code, userId, now);
        InterruptStartedAttempt(userAttempts);
    }

    // Until races can be played, only solo attempts show that the player has reached the treasure.
    private static void EnsureHuntNotCompleted(IReadOnlyList<TreasureHuntAttempt> userAttempts)
    {
        if (userAttempts.Any(attempt => attempt.Status == AttemptStatus.Completed))
        {
            throw new DomainException("You have already reached the treasure of this treasure hunt.");
        }
    }

    private static void InterruptStartedAttempt(IReadOnlyList<TreasureHuntAttempt> userAttempts)
    {
        foreach (var attempt in userAttempts.Where(attempt => attempt.Status == AttemptStatus.Started))
        {
            attempt.Abandon();
        }
    }
}
