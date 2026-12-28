namespace Games.Domain.TeamRuns;

// Not stored: what RaceStatistics needs of one team of a finished race, read without loading the team's run.
public sealed record TeamSteps(
    Guid TeamId,
    int Place,
    DateTime? ArrivedAt,
    IReadOnlyList<Guid> MemberIds,
    IReadOnlyList<SolvedStep> Steps);
