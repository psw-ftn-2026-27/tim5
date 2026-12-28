namespace Games.Domain.TreasureHuntAttempts;

// The only place that orders a hunt's leaderboard, so the badges and the notification about dropping out of the
// first three places cannot disagree.
public static class TreasureHuntLeaderboard
{
    private const int PodiumSize = 3;

    // The shortest duration first and, for the same duration, the earlier completion.
    public static IReadOnlyList<TreasureHuntAttempt> SelectPodium(IEnumerable<TreasureHuntAttempt> attempts)
    {
        return attempts
            .Where(attempt => attempt.Status == AttemptStatus.Completed)
            .OrderBy(attempt => attempt.Duration)
            .ThenBy(attempt => attempt.CompletedAt)
            .Take(PodiumSize)
            .ToList();
    }

    // Empty when the new completion pushes no one off: it is behind the third place, the podium was not full before it,
    // or it only moves the attempts on the podium among the first three places.
    public static TreasureHuntAttempt? FindPushedOffPodium(
        IReadOnlyList<TreasureHuntAttempt> completedAttempts,
        TreasureHuntAttempt newlyCompleted)
    {
        var podiumBefore = SelectPodium(completedAttempts);
        var podiumAfter = SelectPodium([.. completedAttempts, newlyCompleted]);

        return podiumBefore.FirstOrDefault(attempt => !podiumAfter.Contains(attempt));
    }
}
