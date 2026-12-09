namespace Games.Domain.PlayerProgresses;

// AverageFulfillmentHours is null when the player has no fulfilled goal.
public sealed record GoalStatisticsSummary(
    IReadOnlyList<GoalTypeStatistics> ByType,
    double? AverageFulfillmentHours);
