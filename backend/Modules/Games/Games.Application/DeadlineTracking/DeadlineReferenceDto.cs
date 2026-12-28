using Games.Domain.DeadlineReminders;

namespace Games.Application.DeadlineTracking;

public sealed record DeadlineReferenceDto(DeadlineKind Kind, Guid DeadlineId);
