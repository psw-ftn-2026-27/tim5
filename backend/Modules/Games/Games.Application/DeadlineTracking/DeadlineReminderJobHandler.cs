using Games.Application.DeadlineReminders;
using Games.Application.PlayerProgresses;
using Games.Application.TreasureHuntAttempts;
using Games.Application.TreasureHunts;
using Games.Domain.DeadlineReminders;
using Notifications.Contracts;
using Shared.Domain.Exceptions;
using Shared.Jobs.Contracts;

namespace Games.Application.DeadlineTracking;

public sealed class DeadlineReminderJobHandler : IJobHandler
{
    public const string ReminderKind = "games.deadline-reminder";

    private readonly IDeadlineReminderRepository _reminderRepository;
    private readonly IPlayerProgressRepository _progressRepository;
    private readonly ITreasureHuntAttemptRepository _attemptRepository;
    private readonly ITreasureHuntRepository _huntRepository;
    private readonly INotificationsApi _notificationsApi;
    private readonly IUnitOfWork _unitOfWork;

    public DeadlineReminderJobHandler(
        IDeadlineReminderRepository reminderRepository,
        IPlayerProgressRepository progressRepository,
        ITreasureHuntAttemptRepository attemptRepository,
        ITreasureHuntRepository huntRepository,
        INotificationsApi notificationsApi,
        IUnitOfWork unitOfWork)
    {
        _reminderRepository = reminderRepository;
        _progressRepository = progressRepository;
        _attemptRepository = attemptRepository;
        _huntRepository = huntRepository;
        _notificationsApi = notificationsApi;
        _unitOfWork = unitOfWork;
    }

    public string Kind => ReminderKind;

    // The subject is the reminder's schedule. A job of a schedule that was replaced or removed finds no reminder
    // and ends without effect; a late or repeated run is safe, because Send decides whether to send.
    public async Task ExecuteAsync(Guid subjectId)
    {
        var reminder = await _reminderRepository.GetByScheduleAsync(subjectId);
        if (reminder is null)
        {
            return;
        }

        if (reminder.DeadlineKind == DeadlineKind.Goal)
        {
            await RemindOfGoalAsync(reminder);
        }
        else
        {
            await RemindOfHuntAttemptAsync(reminder);
        }
    }

    // A removed goal is gone, so its deadline is no longer active.
    private async Task RemindOfGoalAsync(DeadlineReminder reminder)
    {
        var progress = await _progressRepository.GetByGoalAsync(reminder.DeadlineId);
        var goal = progress?.Goals.Single(goal => goal.Id == reminder.DeadlineId);

        var isSent = reminder.Send(goal?.ActiveDeadline, DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();

        if (isSent)
        {
            await _notificationsApi.SendAsync(
                reminder.UserId,
                NotificationType.Challenge,
                "Your goal's deadline is near",
                $"Only {reminder.HoursBefore} h are left until the deadline of your goal {GoalTitle.Compose(goal!.Type, goal.TargetValue)}.",
                "/games/goals");
        }
    }

    private async Task RemindOfHuntAttemptAsync(DeadlineReminder reminder)
    {
        var attempt = await _attemptRepository.GetByIdAsync(reminder.DeadlineId);

        var isSent = reminder.Send(attempt?.ActiveDeadline, DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();

        if (isSent)
        {
            var hunt = await _huntRepository.GetByIdAsync(attempt!.HuntId);
            if (hunt is null)
            {
                throw new NotFoundException("The treasure hunt no longer exists.");
            }

            await _notificationsApi.SendAsync(
                reminder.UserId,
                NotificationType.Challenge,
                "Your treasure hunt challenge's deadline is near",
                $"Only {reminder.HoursBefore} h are left to solve the active challenge of the treasure hunt {hunt.Name}.",
                $"/games/hunts/{hunt.Id}/attempt");
        }
    }
}
