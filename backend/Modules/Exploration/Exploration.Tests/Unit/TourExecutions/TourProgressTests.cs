using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using FluentAssertions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Unit.TourExecutions;

public class TourProgressTests
{
    private static readonly DateTime PublishedAt = new(2026, 11, 2, 9, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime StartedAt = new(2026, 11, 17, 9, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime CheckedAt = new(2026, 11, 17, 9, 30, 0, DateTimeKind.Utc);
    private static readonly Location ClockTower = new(45.2517, 19.8620);
    private static readonly Location Galleries = new(45.2530, 19.8636);
    private static readonly Location UpperPlateau = new(45.2522, 19.8660);

    private static Tour CreatePublishedTourWithThreeKeyPoints()
    {
        var tour = new Tour(WellKnownUsers.Explorer, "Tajne Petrovaradina", new string('o', 100), TourDifficulty.Easy, ["tvrđava"], new GroupSize(1, 10));
        tour.AddTransportTime(TransportMode.Walking, 60);
        tour.AddKeyPoint("Sahat kula", "Opis tačke.", Guid.NewGuid(), "Prva tajna.", true, ClockTower);
        tour.AddKeyPoint("Ulaz u galerije", "Opis tačke.", Guid.NewGuid(), "Druga tajna.", false, Galleries);
        tour.AddKeyPoint("Gornji plato", "Opis tačke.", Guid.NewGuid(), "Treća tajna.", false, UpperPlateau);
        tour.Publish(new Price(true, 0), PublishedAt);
        return tour;
    }

    private static TourExecution CreateActiveExecution(Tour tour) =>
        new(WellKnownUsers.SecondExplorer, tour.Id, ClockTower, StartedAt);

    [Fact]
    public void Explorer_near_the_next_key_point_completes_it_with_the_time_it_was_reached()
    {
        var tour = CreatePublishedTourWithThreeKeyPoints();
        var execution = CreateActiveExecution(tour);
        var elevenMetersFromClockTower = new Location(45.2518, 19.8620);

        TourProgress.CheckPosition(execution, tour, elevenMetersFromClockTower, CheckedAt);

        execution.CompletedKeyPoints.Should().Equal(new CompletedKeyPoint(tour.KeyPoints[0].Id, CheckedAt));
        execution.Status.Should().Be(TourExecutionStatus.Active);
    }

    [Fact]
    public void Completing_a_key_point_sets_the_completion_to_the_completed_key_points_divided_by_all_key_points_of_the_tour()
    {
        var tour = CreatePublishedTourWithThreeKeyPoints();
        var execution = CreateActiveExecution(tour);
        execution.CompleteKeyPoint(tour.KeyPoints[0].Id, StartedAt.AddMinutes(5), false, tour.KeyPoints.Count);

        TourProgress.CheckPosition(execution, tour, Galleries, CheckedAt);

        execution.CompletionPercentage.Should().BeApproximately(66.67m, 0.01m);
        execution.LastActivity.Should().Be(CheckedAt);
    }

    [Fact]
    public void Explorer_far_from_the_next_key_point_does_not_complete_it_but_the_activity_is_recorded()
    {
        var tour = CreatePublishedTourWithThreeKeyPoints();
        var execution = CreateActiveExecution(tour);
        var hundredMetersFromClockTower = new Location(45.2526, 19.8620);

        TourProgress.CheckPosition(execution, tour, hundredMetersFromClockTower, CheckedAt);

        execution.CompletedKeyPoints.Should().BeEmpty();
        execution.LastActivity.Should().Be(CheckedAt);
        execution.RecordedPositions[^1].Should().Be(new RecordedPosition(hundredMetersFromClockTower, CheckedAt));
    }

    [Fact]
    public void Key_point_that_is_not_next_is_not_completed_even_when_the_explorer_stands_right_next_to_it()
    {
        var tour = CreatePublishedTourWithThreeKeyPoints();
        var execution = CreateActiveExecution(tour);

        TourProgress.CheckPosition(execution, tour, Galleries, CheckedAt);

        execution.CompletedKeyPoints.Should().BeEmpty();
    }

    [Fact]
    public void Completing_the_last_key_point_ends_the_execution_as_completed_with_its_completion_time()
    {
        var tour = CreatePublishedTourWithThreeKeyPoints();
        var execution = CreateActiveExecution(tour);
        execution.CompleteKeyPoint(tour.KeyPoints[0].Id, StartedAt.AddMinutes(5), false, tour.KeyPoints.Count);
        execution.CompleteKeyPoint(tour.KeyPoints[1].Id, StartedAt.AddMinutes(15), false, tour.KeyPoints.Count);

        TourProgress.CheckPosition(execution, tour, UpperPlateau, CheckedAt);

        execution.Status.Should().Be(TourExecutionStatus.Completed);
        execution.EndedAt.Should().Be(CheckedAt);
        execution.CompletedKeyPoints.Select(completed => completed.KeyPointId).Should().Equal(tour.KeyPoints.Select(keyPoint => keyPoint.Id));
    }

    [Fact]
    public void Abandoned_execution_missed_every_key_point_after_the_last_reached_one()
    {
        var tour = CreatePublishedTourWithThreeKeyPoints();
        var execution = CreateActiveExecution(tour);
        execution.CompleteKeyPoint(tour.KeyPoints[0].Id, StartedAt.AddMinutes(5), false, tour.KeyPoints.Count);
        execution.Abandon();

        var missed = TourProgress.MissedKeyPoints(execution, tour, CheckedAt);

        missed.Should().Equal(tour.KeyPoints[1], tour.KeyPoints[2]);
    }

    [Fact]
    public void Execution_abandoned_before_the_first_key_point_missed_every_key_point()
    {
        var tour = CreatePublishedTourWithThreeKeyPoints();
        var execution = CreateActiveExecution(tour);
        execution.Abandon();

        var missed = TourProgress.MissedKeyPoints(execution, tour, CheckedAt);

        missed.Should().Equal(tour.KeyPoints[0], tour.KeyPoints[1], tour.KeyPoints[2]);
    }

    [Fact]
    public void Active_execution_without_activity_for_more_than_a_day_missed_the_key_points_after_the_last_reached_one()
    {
        var tour = CreatePublishedTourWithThreeKeyPoints();
        var execution = CreateActiveExecution(tour);
        execution.CompleteKeyPoint(tour.KeyPoints[0].Id, StartedAt.AddMinutes(5), false, tour.KeyPoints.Count);

        var missed = TourProgress.MissedKeyPoints(execution, tour, StartedAt.AddHours(25));

        missed.Should().Equal(tour.KeyPoints[1], tour.KeyPoints[2]);
    }

    [Fact]
    public void Recently_active_execution_has_no_missed_key_points()
    {
        var tour = CreatePublishedTourWithThreeKeyPoints();
        var execution = CreateActiveExecution(tour);

        var missed = TourProgress.MissedKeyPoints(execution, tour, CheckedAt);

        missed.Should().BeEmpty();
    }

    [Fact]
    public void Completed_execution_has_no_missed_key_points()
    {
        var tour = CreatePublishedTourWithThreeKeyPoints();
        var execution = CreateActiveExecution(tour);
        execution.CompleteKeyPoint(tour.KeyPoints[0].Id, StartedAt.AddMinutes(5), false, tour.KeyPoints.Count);
        execution.CompleteKeyPoint(tour.KeyPoints[1].Id, StartedAt.AddMinutes(15), false, tour.KeyPoints.Count);
        execution.CompleteKeyPoint(tour.KeyPoints[2].Id, StartedAt.AddMinutes(25), true, tour.KeyPoints.Count);

        var missed = TourProgress.MissedKeyPoints(execution, tour, StartedAt.AddHours(25));

        missed.Should().BeEmpty();
    }
}
