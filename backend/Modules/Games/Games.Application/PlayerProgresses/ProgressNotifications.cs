using Games.Domain.PlayerProgresses;
using Notifications.Contracts;

namespace Games.Application.PlayerProgresses;

// The one place that composes the notifications about goals and titles. The caller sends a change only after saving it.
// The links are stored in the sent notifications, so renaming those pages would break them.
public static class ProgressNotifications
{
    public static async Task SendAsync(INotificationsApi notificationsApi, ProgressChange change)
    {
        foreach (var goal in change.FulfilledGoals)
        {
            await notificationsApi.SendAsync(
                change.UserId,
                NotificationType.Challenge,
                "You fulfilled your goal",
                $"Your goal {GoalTitle.Compose(goal.Type, goal.TargetValue)} is fulfilled. Your progress is {goal.Progress} of {goal.TargetValue}.",
                $"/games/goals/{goal.Id}");
        }

        foreach (var goal in change.ExpiredGoals)
        {
            await notificationsApi.SendAsync(
                change.UserId,
                NotificationType.Challenge,
                "Your goal expired",
                $"The deadline of your goal {GoalTitle.Compose(goal.Type, goal.TargetValue)} has passed. Your progress is {goal.Progress} of {goal.TargetValue}.",
                $"/games/goals/{goal.Id}");
        }

        foreach (var achieved in change.AchievedTitles)
        {
            await notificationsApi.SendAsync(
                change.UserId,
                NotificationType.Challenge,
                "You achieved a new title",
                $"Your XP earned you the title {achieved.Title.Name}.",
                "/games/progress");
        }
    }
}
