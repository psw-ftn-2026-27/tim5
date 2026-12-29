using Games.Domain.DeadlineReminders;

namespace Games.Application.DeadlineTracking;

// A goal has a progress percentage; a hunt attempt has the hunt it leads to and its solved challenges out of all,
// the quiz included. ReminderHoursBefore is empty when no reminder is set.
public sealed record DeadlineDto(
    DeadlineKind Kind,
    Guid DeadlineId,
    Guid? HuntId,
    string Name,
    DateTime Deadline,
    int? ProgressPercentage,
    int? SolvedChallengeCount,
    int? ChallengeCount,
    bool IsAtRisk,
    int? ReminderHoursBefore,
    List<int> OfferedReminderHours);
