using Games.Domain.DeadlineReminders;

namespace Games.Application.DeadlineTracking;

public sealed record ReminderSettingDto(DeadlineKind DeadlineKind, Guid DeadlineId, int HoursBefore);
