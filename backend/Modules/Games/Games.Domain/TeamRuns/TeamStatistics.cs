namespace Games.Domain.TeamRuns;

// Not stored. AverageStepTime is empty for a team without a solved step, and GapToWinner for a team
// that did not reach the treasure or when the winner did not reach it.
public sealed record TeamStatistics(
    Guid TeamId,
    int Place,
    DateTime? ArrivedAt,
    int SolvedStepCount,
    TimeSpan? AverageStepTime,
    TimeSpan? GapToWinner,
    IReadOnlyList<MemberSteps> StepsByMember);
