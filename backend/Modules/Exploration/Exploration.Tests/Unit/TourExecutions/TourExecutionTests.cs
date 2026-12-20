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
    private static readonly DateTime AbandonedAt = new(2026, 11, 17, 10, 0, 0, DateTimeKind.Utc);

    private static TourExecution CreateActiveExecution() =>
        new(WellKnownUsers.SecondExplorer, Guid.NewGuid(), new Location(45.2551, 19.8451), StartedAt);

    [Fact]
    public void Abandoned_execution_is_marked_as_abandoned_with_its_abandoning_time()
    {
        var execution = CreateActiveExecution();

        execution.Abandon(AbandonedAt);

        execution.Status.Should().Be(TourExecutionStatus.Abandoned);
        execution.EndedAt.Should().Be(AbandonedAt);
    }

    [Fact]
    public void Abandoned_execution_cannot_be_abandoned_again()
    {
        var execution = CreateActiveExecution();
        execution.Abandon(AbandonedAt);

        var abandoning = () => execution.Abandon(AbandonedAt.AddHours(1));

        abandoning.Should().Throw<DomainException>();
        execution.EndedAt.Should().Be(AbandonedAt);
    }

    [Fact]
    public void Position_check_on_an_execution_that_is_no_longer_active_is_rejected()
    {
        var execution = CreateActiveExecution();
        execution.Abandon(AbandonedAt);

        var recording = () => execution.RecordActivity(AbandonedAt.AddMinutes(10));

        recording.Should().Throw<DomainException>();
        execution.LastActivity.Should().Be(StartedAt);
    }

    [Theory]
    [InlineData(23 * 60, false)]
    [InlineData(24 * 60, false)]
    [InlineData(24 * 60 + 1, true)]
    public void Active_execution_counts_as_abandoned_only_after_more_than_a_day_without_activity(int minutesWithoutActivity, bool isAbandoned)
    {
        var execution = CreateActiveExecution();
        var lastActivity = StartedAt.AddMinutes(30);
        execution.RecordActivity(lastActivity);

        var result = execution.IsAbandonedAt(lastActivity.AddMinutes(minutesWithoutActivity));

        result.Should().Be(isAbandoned);
        execution.Status.Should().Be(TourExecutionStatus.Active);
    }

    [Fact]
    public void Execution_abandoned_by_the_tourist_counts_as_abandoned_right_away()
    {
        var execution = CreateActiveExecution();
        execution.Abandon(AbandonedAt);

        var result = execution.IsAbandonedAt(AbandonedAt);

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
        execution.Abandon(AbandonedAt);

        var keyPointId = execution.AbandonedAfterKeyPointId();

        keyPointId.Should().Be(lastKeyPointId);
    }

    [Fact]
    public void Abandoned_execution_without_a_completed_key_point_is_attributed_to_the_place_before_the_first_key_point()
    {
        var execution = CreateActiveExecution();
        execution.Abandon(AbandonedAt);

        var keyPointId = execution.AbandonedAfterKeyPointId();

        keyPointId.Should().BeNull();
    }
}
