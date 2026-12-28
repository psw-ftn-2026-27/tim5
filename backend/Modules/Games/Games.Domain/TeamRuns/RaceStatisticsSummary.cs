namespace Games.Domain.TeamRuns;

// Not stored. The teams are in the order of their places; FastestStep is empty when no team solved a step.
public sealed record RaceStatisticsSummary(IReadOnlyList<TeamStatistics> Teams, FastestStep? FastestStep);
