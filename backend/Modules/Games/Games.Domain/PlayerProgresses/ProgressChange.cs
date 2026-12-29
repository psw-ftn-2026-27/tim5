namespace Games.Domain.PlayerProgresses;

// What one action on a player's progress has just changed; it is not stored.
public sealed record ProgressChange(
    Guid UserId,
    IReadOnlyList<Goal> FulfilledGoals,
    IReadOnlyList<Goal> ExpiredGoals,
    IReadOnlyList<AchievedTitle> AchievedTitles)
{
    public static ProgressChange Empty(Guid userId)
    {
        return new ProgressChange(userId, [], [], []);
    }
}
