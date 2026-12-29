using Games.Application.DeadlineReminders;
using Games.Application.PlayerProgresses;
using Games.Application.TreasureHuntAttempts;
using Games.Domain.DeadlineReminders;

namespace Games.Application.DeadlineTracking;

public sealed class DeadlineTrackingQueries
{
    private readonly IPlayerProgressReadRepository _progressReadRepository;
    private readonly ITreasureHuntAttemptReadRepository _attemptReadRepository;
    private readonly IDeadlineReminderReadRepository _reminderReadRepository;

    public DeadlineTrackingQueries(
        IPlayerProgressReadRepository progressReadRepository,
        ITreasureHuntAttemptReadRepository attemptReadRepository,
        IDeadlineReminderReadRepository reminderReadRepository)
    {
        _progressReadRepository = progressReadRepository;
        _attemptReadRepository = attemptReadRepository;
        _reminderReadRepository = reminderReadRepository;
    }

    // The player's active goals and started attempts whose deadline has not passed, the least time left first.
    // Every deadline is judged at the same moment.
    public async Task<List<DeadlineDto>> GetDeadlinesAsync(Guid userId)
    {
        var now = DateTime.UtcNow;
        var goals = await _progressReadRepository.GetActiveGoalDeadlinesAsync(userId, now);
        var attempts = await _attemptReadRepository.GetStartedAttemptDeadlinesAsync(userId, now);
        var reminders = await _reminderReadRepository.GetSetRemindersAsync(userId);

        var goalDeadlines = goals.Select(goal =>
        {
            var progress = DeadlineProgress.ForGoal(goal.SetAt, goal.Deadline, goal.Progress, goal.TargetValue);
            return new DeadlineDto(
                DeadlineKind.Goal,
                goal.GoalId,
                null,
                GoalTitle.Compose(goal.Type, goal.TargetValue),
                goal.Deadline,
                (int)(progress.ProgressShare * 100),
                null,
                null,
                progress.IsAtRisk(now),
                HoursBeforeOf(reminders, DeadlineKind.Goal, goal.GoalId),
                DeadlineReminder.OfferedHours(DeadlineKind.Goal, goal.Deadline, now));
        });

        var attemptDeadlines = attempts.Select(attempt => new DeadlineDto(
            DeadlineKind.HuntAttempt,
            attempt.AttemptId,
            attempt.HuntId,
            attempt.HuntName,
            attempt.ExpiresAt,
            null,
            attempt.SolvedChallengeCount,
            attempt.LocationChallengeCount + 1,
            DeadlineProgress.ForHuntAttempt(
                attempt.ExpiresAt,
                attempt.SolvedChallengeCount,
                attempt.DiscoveredPointCount,
                attempt.PointsInActiveChallenge).IsAtRisk(now),
            HoursBeforeOf(reminders, DeadlineKind.HuntAttempt, attempt.AttemptId),
            DeadlineReminder.OfferedHours(DeadlineKind.HuntAttempt, attempt.ExpiresAt, now)));

        return goalDeadlines
            .Concat(attemptDeadlines)
            .OrderBy(deadline => deadline.Deadline)
            .ToList();
    }

    private static int? HoursBeforeOf(List<ReminderSettingDto> reminders, DeadlineKind kind, Guid deadlineId)
    {
        return reminders
            .Where(reminder => reminder.DeadlineKind == kind && reminder.DeadlineId == deadlineId)
            .Select(reminder => (int?)reminder.HoursBefore)
            .FirstOrDefault();
    }
}
