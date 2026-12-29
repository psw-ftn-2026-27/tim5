using Games.Domain.PlayerProgresses;

namespace Games.Application.PlayerProgresses;

// A goal has no name of its own, so the deadline list and the notifications name it by its type and target.
public static class GoalTitle
{
    public static string Compose(GoalType type, int targetValue)
    {
        return type == GoalType.CollectXp
            ? $"Collect {targetValue} XP"
            : $"Solve {targetValue} location challenges";
    }
}
