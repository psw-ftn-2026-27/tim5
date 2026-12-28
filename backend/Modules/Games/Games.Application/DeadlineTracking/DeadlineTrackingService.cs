using Games.Application.DeadlineReminders;
using Games.Application.PlayerProgresses;
using Games.Application.TreasureHuntAttempts;
using Games.Domain.DeadlineReminders;
using Shared.Domain.Exceptions;
using Shared.Jobs.Contracts;

namespace Games.Application.DeadlineTracking;

public sealed class DeadlineTrackingService
{
    private readonly IDeadlineReminderRepository _reminderRepository;
    private readonly IPlayerProgressRepository _progressRepository;
    private readonly ITreasureHuntAttemptRepository _attemptRepository;
    private readonly IJobScheduler _jobScheduler;
    private readonly IUnitOfWork _unitOfWork;

    public DeadlineTrackingService(
        IDeadlineReminderRepository reminderRepository,
        IPlayerProgressRepository progressRepository,
        ITreasureHuntAttemptRepository attemptRepository,
        IJobScheduler jobScheduler,
        IUnitOfWork unitOfWork)
    {
        _reminderRepository = reminderRepository;
        _progressRepository = progressRepository;
        _attemptRepository = attemptRepository;
        _jobScheduler = jobScheduler;
        _unitOfWork = unitOfWork;
    }

    // Also changes a reminder that is already set. The send job of the previous choice is not cancelled:
    // it no longer finds the reminder by its schedule, so it sends nothing.
    public async Task SetReminderAsync(Guid userId, ReminderInputDto dto)
    {
        var activeDeadline = await GetActiveDeadlineAsync(userId, dto.Kind, dto.DeadlineId);

        var reminder = await _reminderRepository.GetByDeadlineAsync(userId, dto.Kind, dto.DeadlineId);
        if (reminder is null)
        {
            reminder = new DeadlineReminder(userId, dto.Kind, dto.DeadlineId, activeDeadline);
            _reminderRepository.Add(reminder);
        }

        reminder.Set(dto.HoursBefore, activeDeadline, DateTime.UtcNow);
        await _jobScheduler.ScheduleJobAsync(
            DeadlineReminderJobHandler.ReminderKind, reminder.ScheduleId!.Value, reminder.SendAt!.Value);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RemoveReminderAsync(Guid userId, DeadlineReferenceDto deadline)
    {
        var reminder = await _reminderRepository.GetByDeadlineAsync(userId, deadline.Kind, deadline.DeadlineId);
        if (reminder is null)
        {
            throw new NotFoundException("You have no reminder for this deadline.");
        }

        reminder.Remove();
        await _unitOfWork.SaveChangesAsync();
    }

    // The deadline is loaded only among the player's own, so another player's deadline is not found.
    private async Task<DateTime?> GetActiveDeadlineAsync(Guid userId, DeadlineKind kind, Guid deadlineId)
    {
        if (kind == DeadlineKind.Goal)
        {
            var progress = await _progressRepository.GetByUserAsync(userId);
            var goal = progress?.Goals.FirstOrDefault(goal => goal.Id == deadlineId);
            if (goal is null)
            {
                throw new NotFoundException("The goal does not exist.");
            }
            return goal.ActiveDeadline;
        }

        var attempt = await _attemptRepository.GetByIdAndUserAsync(deadlineId, userId);
        if (attempt is null)
        {
            throw new NotFoundException("The treasure hunt attempt does not exist.");
        }
        return attempt.ActiveDeadline;
    }
}
