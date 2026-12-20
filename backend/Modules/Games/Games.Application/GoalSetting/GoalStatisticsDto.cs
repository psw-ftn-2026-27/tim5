namespace Games.Application.GoalSetting;

// AverageFulfillmentHours is null when the player has no fulfilled goal.
public sealed record GoalStatisticsDto(List<GoalTypeStatisticsDto> ByType, double? AverageFulfillmentHours);
