using Games.Application.DeadlineTracking;

namespace Games.Application.DeadlineReminders;

public interface IDeadlineReminderReadRepository
{
    Task<List<ReminderSettingDto>> GetSetRemindersAsync(Guid userId);
}
