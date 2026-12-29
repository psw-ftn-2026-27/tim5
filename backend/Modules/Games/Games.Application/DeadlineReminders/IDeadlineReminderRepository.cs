using Games.Domain.DeadlineReminders;

namespace Games.Application.DeadlineReminders;

public interface IDeadlineReminderRepository
{
    Task<DeadlineReminder?> GetByDeadlineAsync(Guid userId, DeadlineKind deadlineKind, Guid deadlineId);
    Task<DeadlineReminder?> GetByScheduleAsync(Guid scheduleId);
    void Add(DeadlineReminder reminder);
}
