using Games.Domain.PlayerProgresses;

namespace Games.Application.GoalSetting;

// FulfilledPercentage is null when the player has no fulfilled or expired goal of this type.
public sealed record GoalTypeStatisticsDto(GoalType Type, double? FulfilledPercentage);
