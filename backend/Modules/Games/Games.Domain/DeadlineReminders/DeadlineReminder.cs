using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.DeadlineReminders;

// One reminder per deadline of a player. It is changed rather than replaced, so a player never has two reminders
// for the same deadline. Every scheduling gets a new ScheduleId, the subject of its send job: a job whose
// ScheduleId the reminder no longer carries finds no reminder and sends nothing.
public sealed class DeadlineReminder : AggregateRoot
{
    private static readonly int[] ReminderHours = [1, 6, 24];
    private const int HuntAttemptLongestReminderHours = 6;

    public Guid UserId { get; private set; }
    public DeadlineKind DeadlineKind { get; private set; }
    public Guid DeadlineId { get; private set; }
    // The deadline the reminder is currently scheduled for.
    public DateTime Deadline { get; private set; }
    // Empty when the reminder is not set.
    public int? HoursBefore { get; private set; }
    // Empty when the reminder is not set, so no send job finds it.
    public Guid? ScheduleId { get; private set; }
    // When the reminder of the current ScheduleId was sent; empty until then.
    public DateTime? SentAt { get; private set; }

    public DateTime? SendAt => HoursBefore is null ? null : Deadline.AddHours(-HoursBefore.Value);

    private DeadlineReminder() { }

    // Created the first time the player sets a reminder for the deadline; Set then chooses the time.
    public DeadlineReminder(Guid userId, DeadlineKind deadlineKind, Guid deadlineId, DateTime? activeDeadline)
        : base(Guid.NewGuid())
    {
        EnsureActive(activeDeadline);

        UserId = userId;
        DeadlineKind = deadlineKind;
        DeadlineId = deadlineId;
        Deadline = activeDeadline!.Value;
    }

    // The reminders a player can still choose: those whose time has not passed, and never 24h for a hunt attempt,
    // whose deadline is at most 24h away.
    public static List<int> OfferedHours(DeadlineKind deadlineKind, DateTime deadline, DateTime now)
    {
        return ReminderHours
            .Where(hours => deadlineKind != DeadlineKind.HuntAttempt || hours <= HuntAttemptLongestReminderHours)
            .Where(hours => deadline.AddHours(-hours) > now)
            .ToList();
    }

    // Also changes a reminder that is already set; the new choice gets a new schedule.
    public void Set(int hoursBefore, DateTime? activeDeadline, DateTime now)
    {
        EnsureActive(activeDeadline);
        if (!OfferedHours(DeadlineKind, activeDeadline!.Value, now).Contains(hoursBefore))
        {
            throw new DomainException("This reminder cannot be chosen for this deadline. Choose a shorter one.");
        }

        Deadline = activeDeadline.Value;
        HoursBefore = hoursBefore;
        ScheduleId = Guid.NewGuid();
        SentAt = null;
    }

    public void Remove()
    {
        HoursBefore = null;
        ScheduleId = null;
    }

    // Moves the reminder to the same time before the new deadline, also when it was already sent for the old one.
    // Returns whether the reminder was removed because its new time has already passed.
    public bool MoveTo(DateTime deadline, DateTime now)
    {
        if (deadline == Deadline)
        {
            return false;
        }

        Deadline = deadline;
        if (HoursBefore is null)
        {
            return false;
        }
        if (SendAt <= now)
        {
            Remove();
            return true;
        }

        ScheduleId = Guid.NewGuid();
        SentAt = null;
        return false;
    }

    // Returns whether the reminder is to be sent now. A deadline that is no longer active removes the reminder;
    // a late job past the deadline and a repeated job of the same schedule send nothing.
    public bool Send(DateTime? activeDeadline, DateTime now)
    {
        if (activeDeadline is null)
        {
            Remove();
            return false;
        }
        if (now >= activeDeadline || SentAt is not null)
        {
            return false;
        }

        SentAt = now;
        return true;
    }

    private static void EnsureActive(DateTime? activeDeadline)
    {
        if (activeDeadline is null)
        {
            throw new DomainException("The deadline is no longer active.");
        }
    }
}
