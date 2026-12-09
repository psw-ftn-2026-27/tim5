using Games.Domain.PlayerProgresses;

namespace Games.Application.GoalSetting;

public sealed record GoalInputDto(GoalType Type, int TargetValue, DateTime Deadline);
