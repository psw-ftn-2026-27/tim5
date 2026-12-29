using Games.Domain.PlayerProgresses;

namespace Games.Application.DeadlineTracking;

// A goal has no name of its own, so the deadline list and the reminder notifications name it by its type and target.
public static class GoalTitle
{
    public static string Compose(GoalType type, int targetValue)
    {
        return type == GoalType.CollectXp
            ? $"Collect {targetValue} XP"
            : $"Solve {targetValue} location challenges";
    }
}
