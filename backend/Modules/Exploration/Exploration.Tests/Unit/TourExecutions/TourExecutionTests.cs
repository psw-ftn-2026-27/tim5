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

    // The first key point is reached at the last activity.
    private static TourExecution CreateExecutionWithFirstOfTwoKeyPointsReached()
    {
        var execution = CreateActiveExecution();
        execution.RecordPosition(DanubePark, LastActivity);
        execution.CompleteKeyPoint(Guid.NewGuid(), LastActivity, false, 2);
        return execution;
    }

    // Walked from the start position to Danube Park, then continued two days later from the Catholic
    // Porta back to the start position.
    private static TourExecution CreateContinuedExecution()
    {
        var execution = CreateActiveExecution();
        execution.RecordPosition(DanubePark, StartedAt.AddMinutes(10));
        execution.Abandon();
        execution.Resume(CatholicPorta, StartedAt.AddDays(2));
        execution.RecordPosition(StartPosition, StartedAt.AddDays(2).AddMinutes(20));
        return execution;
    }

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
    public void Active_execution_without_activity_for_more_than_a_day_records_no_new_position()
    {
        var execution = CreateActiveExecution();
        execution.RecordPosition(DanubePark, LastActivity);

        var recording = () => execution.RecordPosition(CatholicPorta, LastActivity.AddHours(25));

        recording.Should().Throw<DomainException>();
        execution.RecordedPositions.Should().Equal(
            new RecordedPosition(StartPosition, StartedAt),
            new RecordedPosition(DanubePark, LastActivity));
        execution.LastActivity.Should().Be(LastActivity);
    }

    [Fact]
    public void Execution_abandoned_by_the_tourist_is_continued_as_active_keeping_its_reached_key_points_and_percentage()
    {
        var execution = CreateExecutionWithFirstOfTwoKeyPointsReached();
        execution.Abandon();
        var resumedAt = LastActivity.AddDays(2);

        execution.Resume(CatholicPorta, resumedAt);

        execution.Status.Should().Be(TourExecutionStatus.Active);
        execution.EndedAt.Should().BeNull();
        execution.CompletedKeyPoints.Should().HaveCount(1);
        execution.CompletionPercentage.Should().Be(50);
        execution.Pauses.Should().Equal(new Pause(LastActivity, resumedAt));
        execution.RecordedPositions[^1].Should().Be(new RecordedPosition(CatholicPorta, resumedAt));
        execution.LastActivity.Should().Be(resumedAt);
    }

    [Fact]
    public void Active_execution_without_activity_for_more_than_a_day_is_continued_keeping_its_reached_key_points_and_percentage()
    {
        var execution = CreateExecutionWithFirstOfTwoKeyPointsReached();
        var resumedAt = LastActivity.AddDays(2);

        execution.Resume(CatholicPorta, resumedAt);

        execution.Status.Should().Be(TourExecutionStatus.Active);
        execution.EndedAt.Should().BeNull();
        execution.CompletedKeyPoints.Should().HaveCount(1);
        execution.CompletionPercentage.Should().Be(50);
        execution.Pauses.Should().Equal(new Pause(LastActivity, resumedAt));
        execution.LastActivity.Should().Be(resumedAt);
    }

    [Fact]
    public void Recently_active_execution_cannot_be_continued()
    {
        var execution = CreateExecutionWithFirstOfTwoKeyPointsReached();

        var resuming = () => execution.Resume(CatholicPorta, LastActivity.AddHours(1));

        resuming.Should().Throw<DomainException>();
        execution.Pauses.Should().BeEmpty();
        execution.LastActivity.Should().Be(LastActivity);
    }

    [Fact]
    public void Completed_execution_cannot_be_continued()
    {
        var execution = CreateActiveExecution();
        execution.RecordPosition(DanubePark, LastActivity);
        execution.CompleteKeyPoint(Guid.NewGuid(), LastActivity, true, 1);

        var resuming = () => execution.Resume(CatholicPorta, LastActivity.AddDays(2));

        resuming.Should().Throw<DomainException>();
        execution.Status.Should().Be(TourExecutionStatus.Completed);
        execution.Pauses.Should().BeEmpty();
    }

    [Fact]
    public void Abandoned_execution_can_be_continued_exactly_seven_days_after_its_last_activity()
    {
        var execution = CreateExecutionWithFirstOfTwoKeyPointsReached();
        execution.Abandon();

        execution.Resume(CatholicPorta, LastActivity.AddDays(7));

        execution.Status.Should().Be(TourExecutionStatus.Active);
    }

    [Fact]
    public void Abandoned_execution_cannot_be_continued_a_moment_after_seven_days_from_its_last_activity()
    {
        var execution = CreateExecutionWithFirstOfTwoKeyPointsReached();
        execution.Abandon();

        var resuming = () => execution.Resume(CatholicPorta, LastActivity.AddDays(7).AddTicks(1));

        resuming.Should().Throw<DomainException>();
        execution.Status.Should().Be(TourExecutionStatus.Abandoned);
        execution.Pauses.Should().BeEmpty();
    }

    [Fact]
    public void Duration_of_a_continued_execution_does_not_include_its_pause()
    {
        var execution = CreateContinuedExecution();

        var duration = execution.Duration();

        duration.Should().Be(TimeSpan.FromMinutes(30));
    }

    [Fact]
    public void Duration_of_an_execution_continued_twice_includes_neither_pause()
    {
        var execution = CreateActiveExecution();
        execution.RecordPosition(DanubePark, StartedAt.AddMinutes(10));
        execution.Abandon();
        execution.Resume(DanubePark, StartedAt.AddDays(2));
        execution.RecordPosition(CatholicPorta, StartedAt.AddDays(2).AddMinutes(20));
        execution.Abandon();
        execution.Resume(CatholicPorta, StartedAt.AddDays(4));
        execution.RecordPosition(StartPosition, StartedAt.AddDays(4).AddMinutes(5));

        var duration = execution.Duration();

        duration.Should().Be(TimeSpan.FromMinutes(35));
    }

    [Fact]
    public void Path_of_a_continued_execution_has_a_part_before_and_a_part_after_the_pause()
    {
        var execution = CreateContinuedExecution();

        var parts = execution.PathParts();

        parts.Should().HaveCount(2);
        parts[0].Select(recorded => recorded.Location).Should().Equal(StartPosition, DanubePark);
        parts[1].Select(recorded => recorded.Location).Should().Equal(CatholicPorta, StartPosition);
    }

    [Fact]
    public void Distance_covered_by_a_continued_execution_leaves_out_the_gap_between_its_parts()
    {
        var execution = CreateContinuedExecution();

        var distance = execution.DistanceCovered();

        distance.Should().BeApproximately(StartPosition.DistanceTo(DanubePark) + CatholicPorta.DistanceTo(StartPosition), 0.001);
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
