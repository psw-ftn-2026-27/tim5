using Games.Domain.DeadlineReminders;

namespace Games.Application.DeadlineTracking;

public sealed record ReminderInputDto(DeadlineKind Kind, Guid DeadlineId, int HoursBefore);
