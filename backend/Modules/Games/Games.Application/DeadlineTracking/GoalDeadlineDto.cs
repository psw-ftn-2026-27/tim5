using Games.Domain.PlayerProgresses;

namespace Games.Application.DeadlineTracking;

public sealed record GoalDeadlineDto(
    Guid GoalId,
    GoalType Type,
    int TargetValue,
    int Progress,
    DateTime SetAt,
    DateTime Deadline);
