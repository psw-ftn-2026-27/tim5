namespace Games.Domain.DeadlineReminders;

// The time window of a deadline and the progress made in it, built from plain values so the deadline list
// does not load aggregates. A deadline is at risk when the progress falls behind the elapsed time.
public sealed record DeadlineProgress
{
    private static readonly TimeSpan HuntChallengeWindow = TimeSpan.FromHours(24);

    public DateTime WindowStart { get; private init; }
    public DateTime WindowEnd { get; private init; }
    public int Achieved { get; private init; }
    public int Total { get; private init; }

    private DeadlineProgress(DateTime windowStart, DateTime windowEnd, int achieved, int total)
    {
        WindowStart = windowStart;
        WindowEnd = windowEnd;
        Achieved = achieved;
        Total = total;
    }

    // From setting the goal to its deadline; the progress is the achieved value out of the target value.
    public static DeadlineProgress ForGoal(DateTime setAt, DateTime deadline, int progress, int target)
    {
        return new DeadlineProgress(setAt, deadline, progress, target);
    }

    // Only the active challenge counts, in the 24h before the deadline: the discovered points of the active
    // location challenge out of all its points, and nothing while the quiz is active. Solving a challenge
    // moves the deadline, so the measuring starts again.
    public static DeadlineProgress ForHuntAttempt(
        DateTime expiresAt,
        int solvedChallengeCount,
        int discoveredPoints,
        int pointsInActiveChallenge)
    {
        var windowStart = expiresAt - HuntChallengeWindow;
        if (solvedChallengeCount == 0)
        {
            return new DeadlineProgress(windowStart, expiresAt, 0, 1);
        }
        return new DeadlineProgress(windowStart, expiresAt, discoveredPoints, pointsInActiveChallenge);
    }

    public double ProgressShare => (double)Achieved / Total;

    public double ElapsedShare(DateTime now)
    {
        return (now - WindowStart) / (WindowEnd - WindowStart);
    }

    public bool IsAtRisk(DateTime now)
    {
        return ProgressShare < ElapsedShare(now);
    }
}
