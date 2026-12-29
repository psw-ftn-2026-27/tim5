using FluentAssertions;
using Games.Domain.DeadlineReminders;
using Xunit;

namespace Games.Tests.Unit.DeadlineReminders;

public class DeadlineProgressTests
{
    private static readonly DateTime SetAt = new(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime ExpiresAt = new(2026, 12, 28, 12, 0, 0, DateTimeKind.Utc);

    // Halfway through the goal's ten days, so half of the target keeps it on track.
    [Theory]
    [InlineData(49, true)]
    [InlineData(50, false)]
    [InlineData(51, false)]
    public void Goal_is_at_risk_only_when_its_progress_falls_below_the_elapsed_time(int progress, bool isAtRisk)
    {
        var deadlineProgress = DeadlineProgress.ForGoal(SetAt, SetAt.AddDays(10), progress, 100);

        var result = deadlineProgress.IsAtRisk(SetAt.AddDays(5));

        result.Should().Be(isAtRisk);
    }

    [Fact]
    public void Hunt_attempt_is_measured_only_in_the_24_hours_before_its_deadline()
    {
        var deadlineProgress = DeadlineProgress.ForHuntAttempt(ExpiresAt, 2, 1, 2);

        deadlineProgress.WindowStart.Should().Be(ExpiresAt.AddHours(-24));
        deadlineProgress.WindowEnd.Should().Be(ExpiresAt);
    }

    // Halfway through the active challenge's 24 hours, so one of its two points keeps it on track.
    [Theory]
    [InlineData(0, true)]
    [InlineData(1, false)]
    public void Hunt_attempt_is_at_risk_only_when_its_active_challenge_falls_behind(int discoveredPoints, bool isAtRisk)
    {
        var deadlineProgress = DeadlineProgress.ForHuntAttempt(ExpiresAt, 2, discoveredPoints, 2);

        var result = deadlineProgress.IsAtRisk(ExpiresAt.AddHours(-12));

        result.Should().Be(isAtRisk);
    }

    [Fact]
    public void Hunt_attempt_has_no_progress_while_its_quiz_is_active()
    {
        var deadlineProgress = DeadlineProgress.ForHuntAttempt(ExpiresAt, 0, 0, 0);

        var result = deadlineProgress.IsAtRisk(ExpiresAt.AddHours(-23));

        result.Should().BeTrue();
    }
}
