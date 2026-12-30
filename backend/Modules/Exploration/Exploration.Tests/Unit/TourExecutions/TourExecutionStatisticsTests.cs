using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Unit.TourExecutions;

public class TourExecutionStatisticsTests
{
    private static readonly DateTime PublishedAt = new(2026, 11, 2, 9, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime StartedAt = new(2026, 11, 17, 9, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Now = new(2026, 11, 20, 9, 0, 0, DateTimeKind.Utc);

    private static Tour CreateDraftTour()
    {
        var tour = new Tour(WellKnownUsers.Explorer, "Stari grad", new string('o', 100), TourDifficulty.Easy, ["grad"], new GroupSize(1, 10));
        tour.AddTransportTime(TransportMode.Walking, 60);
        tour.AddKeyPoint("Trg", "Opis tačke.", Guid.NewGuid(), null, true, new Location(45.25, 19.84));
        tour.AddKeyPoint("Park", "Opis tačke.", Guid.NewGuid(), null, false, new Location(45.26, 19.85));
        tour.AddKeyPoint("Porta", "Opis tačke.", Guid.NewGuid(), null, false, new Location(45.27, 19.86));
        return tour;
    }

    private static Tour CreatePublishedTour()
    {
        var tour = CreateDraftTour();
        tour.Publish(new Price(true, 0), PublishedAt);
        return tour;
    }

    private static TourExecution CreateExecution(Tour tour) =>
        new(WellKnownUsers.SecondExplorer, tour.Id, new Location(45.25, 19.84), StartedAt);

    private static TourExecution CreateAbandonedExecution(Tour tour, int completedKeyPoints)
    {
        var execution = CreateExecution(tour);
        var keyPoints = tour.KeyPoints.OrderBy(keyPoint => keyPoint.Order).ToList();
        for (var index = 0; index < completedKeyPoints; index++)
        {
            execution.CompleteKeyPoint(keyPoints[index].Id, StartedAt.AddMinutes(10 * (index + 1)), false, keyPoints.Count);
        }
        execution.Abandon();
        return execution;
    }

    private static TourExecution CreateCompletedExecution(Tour tour, int minutesToFinish)
    {
        var execution = CreateExecution(tour);
        var keyPoints = tour.KeyPoints.OrderBy(keyPoint => keyPoint.Order).ToList();
        execution.RecordPosition(keyPoints[0].Location, StartedAt.AddMinutes(1));
        execution.CompleteKeyPoint(keyPoints[0].Id, StartedAt.AddMinutes(1), false, keyPoints.Count);
        execution.RecordPosition(keyPoints[1].Location, StartedAt.AddMinutes(2));
        execution.CompleteKeyPoint(keyPoints[1].Id, StartedAt.AddMinutes(2), false, keyPoints.Count);
        execution.RecordPosition(keyPoints[2].Location, StartedAt.AddMinutes(minutesToFinish));
        execution.CompleteKeyPoint(keyPoints[2].Id, StartedAt.AddMinutes(minutesToFinish), true, keyPoints.Count);
        return execution;
    }

    // Reaches the first key point after 10 minutes, pauses for two days, then reaches the second one
    // 20 minutes and the last one 30 minutes after being continued.
    private static TourExecution CreateCompletedExecutionWithAPause(Tour tour)
    {
        var execution = CreateExecution(tour);
        var keyPoints = tour.KeyPoints.OrderBy(keyPoint => keyPoint.Order).ToList();
        var resumedAt = StartedAt.AddDays(2);
        execution.RecordPosition(keyPoints[0].Location, StartedAt.AddMinutes(10));
        execution.CompleteKeyPoint(keyPoints[0].Id, StartedAt.AddMinutes(10), false, keyPoints.Count);
        execution.Abandon();
        execution.Resume(keyPoints[0].Location, resumedAt);
        execution.RecordPosition(keyPoints[1].Location, resumedAt.AddMinutes(20));
        execution.CompleteKeyPoint(keyPoints[1].Id, resumedAt.AddMinutes(20), false, keyPoints.Count);
        execution.RecordPosition(keyPoints[2].Location, resumedAt.AddMinutes(30));
        execution.CompleteKeyPoint(keyPoints[2].Id, resumedAt.AddMinutes(30), true, keyPoints.Count);
        return execution;
    }

    [Fact]
    public void Totals_add_up_to_the_started_executions_and_the_average_duration_comes_only_from_completed_ones()
    {
        var tour = CreatePublishedTour();
        var inactive = CreateExecution(tour);
        var recentlyActive = new TourExecution(WellKnownUsers.SecondExplorer, tour.Id, new Location(45.25, 19.84), Now.AddHours(-2));
        recentlyActive.RecordPosition(new Location(45.25, 19.84), Now.AddHours(-1));
        List<TourExecution> executions =
        [
            CreateCompletedExecution(tour, 60),
            CreateCompletedExecution(tour, 90),
            CreateAbandonedExecution(tour, 0),
            inactive,
            recentlyActive
        ];

        var summary = TourExecutionStatistics.Calculate(tour, executions, Now);

        summary.Started.Should().Be(5);
        summary.Completed.Should().Be(2);
        summary.Abandoned.Should().Be(2);
        summary.InProgress.Should().Be(1);
        summary.AverageDuration.Should().Be(TimeSpan.FromMinutes(75));
    }

    [Fact]
    public void Each_key_point_shows_how_many_executions_reached_it_their_share_and_the_average_time_from_the_previous_one()
    {
        var tour = CreatePublishedTour();
        var keyPoints = tour.KeyPoints.OrderBy(keyPoint => keyPoint.Order).ToList();
        var walkedToTheEnd = CreateExecution(tour);
        walkedToTheEnd.CompleteKeyPoint(keyPoints[0].Id, StartedAt.AddMinutes(10), false, keyPoints.Count);
        walkedToTheEnd.CompleteKeyPoint(keyPoints[1].Id, StartedAt.AddMinutes(40), false, keyPoints.Count);
        walkedToTheEnd.CompleteKeyPoint(keyPoints[2].Id, StartedAt.AddMinutes(60), true, keyPoints.Count);
        var stoppedAtTheSecond = CreateExecution(tour);
        stoppedAtTheSecond.CompleteKeyPoint(keyPoints[0].Id, StartedAt.AddMinutes(20), false, keyPoints.Count);
        stoppedAtTheSecond.CompleteKeyPoint(keyPoints[1].Id, StartedAt.AddMinutes(40), false, keyPoints.Count);
        var stoppedAtTheFirst = CreateExecution(tour);
        stoppedAtTheFirst.CompleteKeyPoint(keyPoints[0].Id, StartedAt.AddMinutes(30), false, keyPoints.Count);
        List<TourExecution> executions = [walkedToTheEnd, stoppedAtTheSecond, stoppedAtTheFirst, CreateExecution(tour)];

        var summary = TourExecutionStatistics.Calculate(tour, executions, Now);

        var places = summary.Places.Skip(1).ToList();
        places.Select(place => place.KeyPoint).Should().Equal(keyPoints);
        places.Select(place => place.Reached).Should().Equal(3, 2, 1);
        places.Select(place => place.ReachedPercentage).Should().Equal(75, 50, 25);
        places.Select(place => place.AverageTimeFromPrevious).Should().Equal(
            TimeSpan.FromMinutes(20), TimeSpan.FromMinutes(25), TimeSpan.FromMinutes(20));
    }

    [Fact]
    public void Pause_counts_neither_in_the_average_duration_nor_in_the_time_between_key_points()
    {
        var tour = CreatePublishedTour();
        List<TourExecution> executions = [CreateCompletedExecutionWithAPause(tour)];

        var summary = TourExecutionStatistics.Calculate(tour, executions, Now);

        summary.AverageDuration.Should().Be(TimeSpan.FromMinutes(40));
        summary.Places.Skip(1).Select(place => place.AverageTimeFromPrevious).Should().Equal(
            TimeSpan.FromMinutes(10), TimeSpan.FromMinutes(20), TimeSpan.FromMinutes(10));
    }

    [Fact]
    public void Place_before_the_first_key_point_is_highlighted_when_most_executions_are_abandoned_there()
    {
        var tour = CreatePublishedTour();
        List<TourExecution> executions =
        [
            CreateAbandonedExecution(tour, 0),
            CreateAbandonedExecution(tour, 0),
            CreateAbandonedExecution(tour, 1)
        ];

        var summary = TourExecutionStatistics.Calculate(tour, executions, Now);

        summary.Places.Select(place => place.Abandonments).Should().Equal(2, 1, 0, 0);
        summary.Places.Select(place => place.IsHighlighted).Should().Equal(true, false, false, false);
    }

    [Fact]
    public void Two_key_points_with_the_same_most_abandonments_are_both_highlighted()
    {
        var tour = CreatePublishedTour();
        List<TourExecution> executions =
        [
            CreateAbandonedExecution(tour, 0),
            CreateAbandonedExecution(tour, 1),
            CreateAbandonedExecution(tour, 1),
            CreateAbandonedExecution(tour, 2),
            CreateAbandonedExecution(tour, 2)
        ];

        var summary = TourExecutionStatistics.Calculate(tour, executions, Now);

        summary.Places.Select(place => place.IsHighlighted).Should().Equal(false, true, true, false);
    }

    [Fact]
    public void Tour_without_abandonments_has_no_highlighted_place()
    {
        var tour = CreatePublishedTour();
        List<TourExecution> executions = [CreateCompletedExecution(tour, 60)];

        var summary = TourExecutionStatistics.Calculate(tour, executions, Now);

        summary.Places.Should().OnlyContain(place => !place.IsHighlighted);
    }

    [Fact]
    public void Tour_without_executions_has_only_zeros()
    {
        var tour = CreatePublishedTour();

        var summary = TourExecutionStatistics.Calculate(tour, [], Now);

        summary.Started.Should().Be(0);
        summary.Completed.Should().Be(0);
        summary.Abandoned.Should().Be(0);
        summary.InProgress.Should().Be(0);
        summary.AverageDuration.Should().BeNull();
        summary.Places.Should().HaveCount(tour.KeyPoints.Count + 1);
        summary.Places.Should().OnlyContain(place =>
            place.Reached == 0 && place.ReachedPercentage == 0 && place.AverageTimeFromPrevious == null
            && place.Abandonments == 0 && !place.IsHighlighted);
    }

    [Fact]
    public void Draft_tour_has_no_statistics()
    {
        var tour = CreateDraftTour();

        var calculating = () => TourExecutionStatistics.Calculate(tour, [], Now);

        calculating.Should().Throw<DomainException>();
    }
}
