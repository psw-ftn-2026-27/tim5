using Games.Domain.PlayerProgresses;

namespace Games.Application.GoalSetting;

// FulfilledAt and ExpiredAt are null until the goal is fulfilled or expired.
public sealed record GoalDto(
    Guid Id,
    GoalType Type,
    int TargetValue,
    int Progress,
    DateTime Deadline,
    DateTime SetAt,
    GoalStatus Status,
    DateTime? FulfilledAt,
    DateTime? ExpiredAt);
