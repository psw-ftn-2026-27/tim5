using Games.Application.DeadlineReminders;
using Games.Application.DeadlineTracking;
using Games.Application.PlayerProgresses;
using Games.Domain.DeadlineReminders;
using Games.Domain.PlayerProgresses;
using Notifications.Contracts;
using Shared.Domain.Exceptions;
using Shared.Jobs.Contracts;

namespace Games.Application.GoalSetting;

public sealed class GoalSettingService
{
    private readonly IPlayerProgressRepository _progressRepository;
    private readonly IDeadlineReminderRepository _reminderRepository;
    private readonly IJobScheduler _jobScheduler;
    private readonly INotificationsApi _notificationsApi;
    private readonly IUnitOfWork _unitOfWork;

    public GoalSettingService(
        IPlayerProgressRepository progressRepository,
        IDeadlineReminderRepository reminderRepository,
        IJobScheduler jobScheduler,
        INotificationsApi notificationsApi,
        IUnitOfWork unitOfWork)
    {
        _progressRepository = progressRepository;
        _reminderRepository = reminderRepository;
        _jobScheduler = jobScheduler;
        _notificationsApi = notificationsApi;
        _unitOfWork = unitOfWork;
    }

    // A player who has not earned XP yet gets a progress with their first goal.
    public async Task SetGoalAsync(Guid userId, GoalInputDto dto)
    {
        var progress = await _progressRepository.GetByUserAsync(userId);
        if (progress is null)
        {
            progress = new PlayerProgress(userId);
            _progressRepository.Add(progress);
        }

        var goal = progress.SetGoal(dto.Type, dto.TargetValue, dto.Deadline, DateTime.UtcNow);
        await _jobScheduler.ScheduleJobAsync(GoalExpiryJobHandler.GoalExpiryKind, goal.Id, goal.Deadline);
        await _unitOfWork.SaveChangesAsync();
    }

    // A goal fulfilled by the change no longer expires, so its job is cancelled instead of moved.
    // The goal's reminder moves with its deadline and a moved reminder gets a new send job; the job of its old
    // schedule is not cancelled, it just no longer finds the reminder. A reminder whose new time has already
    // passed is removed. The player is told of a fulfilled goal and of a removed reminder after the save, in
    // Notifications' own transaction.
    public async Task ChangeGoalAsync(Guid userId, Guid goalId, GoalChangeDto dto)
    {
        var progress = await GetProgressAsync(userId);
        var now = DateTime.UtcNow;

        var change = progress.ChangeGoal(goalId, dto.TargetValue, dto.Deadline, now);
        var goal = progress.Goals.Single(goal => goal.Id == goalId);
        if (change.FulfilledGoals.Count > 0)
        {
            await _jobScheduler.CancelJobAsync(GoalExpiryJobHandler.GoalExpiryKind, goalId);
        }
        else
        {
            await _jobScheduler.ScheduleJobAsync(GoalExpiryJobHandler.GoalExpiryKind, goalId, goal.Deadline);
        }

        var reminder = await _reminderRepository.GetByDeadlineAsync(userId, DeadlineKind.Goal, goalId);
        var isReminderRemoved = false;
        if (reminder is not null)
        {
            var scheduleIdBefore = reminder.ScheduleId;
            isReminderRemoved = reminder.MoveTo(goal.Deadline, now);
            if (reminder.ScheduleId is not null && reminder.ScheduleId != scheduleIdBefore)
            {
                await _jobScheduler.ScheduleJobAsync(
                    DeadlineReminderJobHandler.ReminderKind, reminder.ScheduleId.Value, reminder.SendAt!.Value);
            }
        }
        await _unitOfWork.SaveChangesAsync();

        await ProgressNotifications.SendAsync(_notificationsApi, change);
        if (isReminderRemoved)
        {
            await _notificationsApi.SendAsync(
                userId,
                NotificationType.Challenge,
                "Your deadline reminder was removed",
                $"The new deadline of your goal {GoalTitle.Compose(goal.Type, goal.TargetValue)} leaves no time for your reminder, so it was removed. You can choose a new one.",
                "/games/deadlines");
        }
    }

    public async Task RemoveGoalAsync(Guid userId, Guid goalId)
    {
        var progress = await GetProgressAsync(userId);

        progress.RemoveGoal(goalId);
        await _jobScheduler.CancelJobAsync(GoalExpiryJobHandler.GoalExpiryKind, goalId);
        await _unitOfWork.SaveChangesAsync();
    }

    // A player without progress has no goals, so the goal does not exist for them.
    private async Task<PlayerProgress> GetProgressAsync(Guid userId)
    {
        var progress = await _progressRepository.GetByUserAsync(userId);
        if (progress is null)
        {
            throw new NotFoundException("The goal does not exist.");
        }
        return progress;
    }
}
