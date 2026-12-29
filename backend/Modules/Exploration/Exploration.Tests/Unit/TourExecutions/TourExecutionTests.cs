using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Unit.TourExecutions;

public class TourExecutionTests
{
    private static readonly DateTime StartedAt = new(2026, 11, 17, 9, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime LastActivity = new(2026, 11, 17, 10, 0, 0, DateTimeKind.Utc);
    private static readonly Location StartPosition = new(45.2551, 19.8451);
    private static readonly Location DanubePark = new(45.2550, 19.8508);
    private static readonly Location CatholicPorta = new(45.2560, 19.8450);

    private static TourExecution CreateActiveExecution() =>
        new(WellKnownUsers.SecondExplorer, Guid.NewGuid(), StartPosition, StartedAt);

    [Fact]
    public void Recording_a_position_of_an_active_execution_adds_the_place_and_time_and_moves_the_last_activity()
    {
        var execution = CreateActiveExecution();

        execution.RecordPosition(DanubePark, LastActivity);

        execution.RecordedPositions.Should().Equal(
            new RecordedPosition(StartPosition, StartedAt),
            new RecordedPosition(DanubePark, LastActivity));
        execution.LastActivity.Should().Be(LastActivity);
    }

    [Fact]
    public void Abandoned_execution_is_marked_as_abandoned_and_ends_at_its_last_activity()
    {
        var execution = CreateActiveExecution();
        execution.RecordPosition(DanubePark, LastActivity);

        execution.Abandon();

        execution.Status.Should().Be(TourExecutionStatus.Abandoned);
        execution.EndedAt.Should().Be(LastActivity);
    }

    [Fact]
    public void Abandoned_execution_cannot_be_abandoned_again()
    {
        var execution = CreateActiveExecution();
        execution.Abandon();

        var abandoning = () => execution.Abandon();

        abandoning.Should().Throw<DomainException>();
        execution.EndedAt.Should().Be(StartedAt);
    }

    [Fact]
    public void Abandoned_execution_records_no_new_position()
    {
        var execution = CreateActiveExecution();
        execution.Abandon();

        var recording = () => execution.RecordPosition(DanubePark, LastActivity);

        recording.Should().Throw<DomainException>();
        execution.RecordedPositions.Should().Equal(new RecordedPosition(StartPosition, StartedAt));
        execution.LastActivity.Should().Be(StartedAt);
    }

    [Fact]
    public void Completed_execution_records_no_new_position()
    {
        var execution = CreateActiveExecution();
        execution.CompleteKeyPoint(Guid.NewGuid(), StartedAt, true, 1);

        var recording = () => execution.RecordPosition(DanubePark, LastActivity);

        recording.Should().Throw<DomainException>();
        execution.RecordedPositions.Should().Equal(new RecordedPosition(StartPosition, StartedAt));
        execution.LastActivity.Should().Be(StartedAt);
    }

    [Fact]
    public void Duration_of_an_execution_abandoned_long_after_its_last_activity_is_measured_to_the_last_activity()
    {
        var execution = CreateActiveExecution();
        execution.RecordPosition(DanubePark, LastActivity);
        execution.Abandon();

        var duration = execution.Duration();

        duration.Should().Be(LastActivity - StartedAt);
    }

    [Fact]
    public void Distance_covered_is_the_sum_of_the_distances_between_consecutive_recorded_positions_from_the_start_position()
    {
        var execution = CreateActiveExecution();
        execution.RecordPosition(DanubePark, StartedAt.AddMinutes(10));
        execution.RecordPosition(CatholicPorta, StartedAt.AddMinutes(20));

        var distance = execution.DistanceCovered();

        distance.Should().BeApproximately(StartPosition.DistanceTo(DanubePark) + DanubePark.DistanceTo(CatholicPorta), 0.001);
    }

    [Fact]
    public void Recently_active_execution_does_not_reveal_the_planned_path()
    {
        var execution = CreateActiveExecution();
        execution.RecordPosition(DanubePark, LastActivity);

        var reveals = execution.RevealsPlannedPath(LastActivity.AddHours(1));

        reveals.Should().BeFalse();
    }

    [Fact]
    public void Active_execution_without_activity_for_more_than_a_day_reveals_the_planned_path()
    {
        var execution = CreateActiveExecution();

        var reveals = execution.RevealsPlannedPath(StartedAt.AddHours(25));

        reveals.Should().BeTrue();
    }

    [Fact]
    public void Abandoned_execution_reveals_the_planned_path()
    {
        var execution = CreateActiveExecution();
        execution.Abandon();

        var reveals = execution.RevealsPlannedPath(StartedAt);

        reveals.Should().BeTrue();
    }

    [Fact]
    public void Completed_execution_reveals_the_planned_path()
    {
        var execution = CreateActiveExecution();
        execution.CompleteKeyPoint(Guid.NewGuid(), LastActivity, true, 1);

        var reveals = execution.RevealsPlannedPath(LastActivity);

        reveals.Should().BeTrue();
    }

    [Theory]
    [InlineData(23 * 60, false)]
    [InlineData(24 * 60, false)]
    [InlineData(24 * 60 + 1, true)]
    public void Active_execution_counts_as_abandoned_only_after_more_than_a_day_without_activity(int minutesWithoutActivity, bool isAbandoned)
    {
        var execution = CreateActiveExecution();
        var lastActivity = StartedAt.AddMinutes(30);
        execution.RecordPosition(DanubePark, lastActivity);

        var result = execution.IsAbandonedAt(lastActivity.AddMinutes(minutesWithoutActivity));

        result.Should().Be(isAbandoned);
        execution.Status.Should().Be(TourExecutionStatus.Active);
    }

    [Fact]
    public void Execution_abandoned_by_the_tourist_counts_as_abandoned_right_away()
    {
        var execution = CreateActiveExecution();
        execution.Abandon();

        var result = execution.IsAbandonedAt(LastActivity);

        result.Should().BeTrue();
    }

    [Fact]
    public void Completed_execution_never_counts_as_abandoned()
    {
        var execution = CreateActiveExecution();
        execution.CompleteKeyPoint(Guid.NewGuid(), StartedAt.AddMinutes(10), true, 1);

        var result = execution.IsAbandonedAt(StartedAt.AddDays(30));

        result.Should().BeFalse();
    }

    [Fact]
    public void Abandoned_execution_is_attributed_to_its_last_completed_key_point()
    {
        var execution = CreateActiveExecution();
        var lastKeyPointId = Guid.NewGuid();
        execution.CompleteKeyPoint(Guid.NewGuid(), StartedAt.AddMinutes(10), false, 3);
        execution.CompleteKeyPoint(lastKeyPointId, StartedAt.AddMinutes(20), false, 3);
        execution.Abandon();

        var keyPointId = execution.AbandonedAfterKeyPointId();

        keyPointId.Should().Be(lastKeyPointId);
    }

    [Fact]
    public void Abandoned_execution_without_a_completed_key_point_is_attributed_to_the_place_before_the_first_key_point()
    {
        var execution = CreateActiveExecution();
        execution.Abandon();

        var keyPointId = execution.AbandonedAfterKeyPointId();

        keyPointId.Should().BeNull();
    }
}
