namespace Games.Domain.PlayerProgresses;

// FulfilledPercentage is null when the player has no fulfilled or expired goal of this type.
public sealed record GoalTypeStatistics(GoalType Type, double? FulfilledPercentage);
