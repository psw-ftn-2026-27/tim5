using FluentAssertions;
using Games.Domain.DeadlineReminders;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.DeadlineReminders;

public class DeadlineReminderTests
{
    private static readonly DateTime Now = new(2026, 12, 28, 12, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Deadline = Now.AddDays(3);

    private static DeadlineReminder CreateReminderSixHoursBefore(DateTime deadline)
    {
        var reminder = new DeadlineReminder(Guid.NewGuid(), DeadlineKind.Goal, Guid.NewGuid(), deadline);
        reminder.Set(6, deadline, Now);
        return reminder;
    }

    [Theory]
    [InlineData(6)]
    [InlineData(5)]
    public void Reminder_whose_time_has_passed_or_is_now_is_rejected(int hoursUntilDeadline)
    {
        var deadline = Now.AddHours(hoursUntilDeadline);
        var reminder = new DeadlineReminder(Guid.NewGuid(), DeadlineKind.Goal, Guid.NewGuid(), deadline);

        var act = () => reminder.Set(6, deadline, Now);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Reminder_cannot_be_created_for_a_deadline_that_is_no_longer_active()
    {
        var act = () => new DeadlineReminder(Guid.NewGuid(), DeadlineKind.Goal, Guid.NewGuid(), null);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Reminder_cannot_be_set_for_a_deadline_that_is_no_longer_active()
    {
        var reminder = CreateReminderSixHoursBefore(Deadline);

        var act = () => reminder.Set(1, null, Now);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Goal_due_in_exactly_24_hours_is_offered_only_the_1_and_6_hour_reminders()
    {
        var offered = DeadlineReminder.OfferedHours(DeadlineKind.Goal, Now.AddHours(24), Now);

        offered.Should().Equal(1, 6);
    }

    [Fact]
    public void Goal_due_in_more_than_24_hours_is_offered_every_reminder()
    {
        var offered = DeadlineReminder.OfferedHours(DeadlineKind.Goal, Now.AddHours(25), Now);

        offered.Should().Equal(1, 6, 24);
    }

    [Fact]
    public void Hunt_attempt_is_never_offered_the_24_hour_reminder()
    {
        var offered = DeadlineReminder.OfferedHours(DeadlineKind.HuntAttempt, Now.AddHours(48), Now);

        offered.Should().Equal(1, 6);
    }

    [Fact]
    public void Hunt_attempt_reminder_of_24_hours_is_rejected()
    {
        var deadline = Now.AddHours(48);
        var reminder = new DeadlineReminder(Guid.NewGuid(), DeadlineKind.HuntAttempt, Guid.NewGuid(), deadline);

        var act = () => reminder.Set(24, deadline, Now);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Moved_deadline_moves_the_reminder_to_the_same_time_before_it_with_a_new_schedule()
    {
        var reminder = CreateReminderSixHoursBefore(Deadline);
        var scheduleBefore = reminder.ScheduleId;
        var newDeadline = Deadline.AddDays(2);

        reminder.MoveTo(newDeadline, Now);

        reminder.SendAt.Should().Be(newDeadline.AddHours(-6));
        reminder.ScheduleId.Should().NotBeNull();
        reminder.ScheduleId.Should().NotBe(scheduleBefore!.Value);
    }

    [Fact]
    public void Moved_deadline_moves_an_already_sent_reminder_and_it_can_be_sent_again()
    {
        var reminder = CreateReminderSixHoursBefore(Deadline);
        reminder.Send(Deadline, Deadline.AddHours(-6));
        var scheduleBefore = reminder.ScheduleId;
        var newDeadline = Deadline.AddDays(2);

        reminder.MoveTo(newDeadline, Deadline.AddHours(-5));

        reminder.SendAt.Should().Be(newDeadline.AddHours(-6));
        reminder.ScheduleId.Should().NotBeNull();
        reminder.ScheduleId.Should().NotBe(scheduleBefore!.Value);
        reminder.SentAt.Should().BeNull();
    }

    [Fact]
    public void Moving_to_the_same_deadline_changes_neither_the_send_time_nor_the_schedule()
    {
        var reminder = CreateReminderSixHoursBefore(Deadline);
        var scheduleBefore = reminder.ScheduleId;

        reminder.MoveTo(Deadline, Now);

        reminder.SendAt.Should().Be(Deadline.AddHours(-6));
        reminder.ScheduleId.Should().Be(scheduleBefore);
    }

    [Theory]
    [InlineData(6)]
    [InlineData(2)]
    public void Reminder_whose_time_passes_with_the_moved_deadline_is_removed_and_the_caller_learns_it(int hoursUntilNewDeadline)
    {
        var reminder = CreateReminderSixHoursBefore(Deadline);

        var isRemoved = reminder.MoveTo(Now.AddHours(hoursUntilNewDeadline), Now);

        isRemoved.Should().BeTrue();
        reminder.HoursBefore.Should().BeNull();
        reminder.ScheduleId.Should().BeNull();
    }

    [Fact]
    public void Reminder_is_sent_at_its_time_for_a_deadline_that_is_still_active()
    {
        var reminder = CreateReminderSixHoursBefore(Deadline);
        var sendTime = Deadline.AddHours(-6);

        var isSent = reminder.Send(Deadline, sendTime);

        isSent.Should().BeTrue();
        reminder.SentAt.Should().Be(sendTime);
    }

    [Fact]
    public void Reminder_of_a_deadline_that_is_no_longer_active_is_not_sent_and_is_removed()
    {
        var reminder = CreateReminderSixHoursBefore(Deadline);

        var isSent = reminder.Send(null, Deadline.AddHours(-6));

        isSent.Should().BeFalse();
        reminder.HoursBefore.Should().BeNull();
        reminder.ScheduleId.Should().BeNull();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void Reminder_is_not_sent_once_the_deadline_has_passed(int hoursAfterDeadline)
    {
        var reminder = CreateReminderSixHoursBefore(Deadline);

        var isSent = reminder.Send(Deadline, Deadline.AddHours(hoursAfterDeadline));

        isSent.Should().BeFalse();
        reminder.SentAt.Should().BeNull();
    }

    [Fact]
    public void Reminder_already_sent_for_the_same_schedule_is_not_sent_again()
    {
        var reminder = CreateReminderSixHoursBefore(Deadline);
        var firstSendTime = Deadline.AddHours(-6);
        reminder.Send(Deadline, firstSendTime);

        var isSent = reminder.Send(Deadline, firstSendTime.AddMinutes(5));

        isSent.Should().BeFalse();
        reminder.SentAt.Should().Be(firstSendTime);
    }
}
