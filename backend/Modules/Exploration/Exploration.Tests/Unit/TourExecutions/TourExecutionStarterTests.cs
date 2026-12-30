using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Unit.TourExecutions;

public class TourExecutionStarterTests
{
    private static readonly Location StartPosition = new(45.2551, 19.8451);
    private static readonly Location ResumePosition = new(45.2550, 19.8508);
    private static readonly DateTime PublishedAt = new(2026, 11, 2, 9, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime StartedAt = new(2026, 11, 17, 9, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime LastActivity = new(2026, 11, 17, 10, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime ResumedAt = new(2026, 11, 19, 9, 0, 0, DateTimeKind.Utc);

    private static Tour CreatePublishedTour()
    {
        var tour = new Tour(WellKnownUsers.Explorer, "Stari grad", new string('o', 100), TourDifficulty.Easy, ["grad"], new GroupSize(1, 10));
        tour.AddTransportTime(TransportMode.Walking, 60);
        tour.AddKeyPoint("Trg", "Opis tačke.", Guid.NewGuid(), null, true, new Location(45.25, 19.84));
        tour.AddKeyPoint("Park", "Opis tačke.", Guid.NewGuid(), null, false, new Location(45.26, 19.85));
        tour.Publish(new Price(true, 0), PublishedAt);
        return tour;
    }

    private static TourExecution CreateAbandonedExecution(Tour tour)
    {
        var execution = new TourExecution(WellKnownUsers.SecondExplorer, tour.Id, StartPosition, StartedAt);
        execution.RecordPosition(StartPosition, LastActivity);
        execution.Abandon();
        return execution;
    }

    // Left active, with its last activity more than a day before ResumedAt.
    private static TourExecution CreateExecutionWithoutRecentActivity(Guid tourId)
    {
        var execution = new TourExecution(WellKnownUsers.SecondExplorer, tourId, StartPosition, StartedAt);
        execution.RecordPosition(StartPosition, LastActivity);
        return execution;
    }

    [Fact]
    public void Tour_that_is_not_purchased_cannot_be_started()
    {
        var tour = CreatePublishedTour();

        var start = () => TourExecutionStarter.Start(WellKnownUsers.SecondExplorer, tour, false, null, StartPosition, StartedAt);

        start.Should().Throw<DomainException>();
    }

    [Fact]
    public void Tourist_with_an_active_execution_cannot_start_another_tour()
    {
        var tour = CreatePublishedTour();
        var activeExecution = new TourExecution(WellKnownUsers.SecondExplorer, Guid.NewGuid(), StartPosition, StartedAt);

        var start = () => TourExecutionStarter.Start(WellKnownUsers.SecondExplorer, tour, true, activeExecution, StartPosition, StartedAt.AddHours(1));

        start.Should().Throw<DomainException>();
        activeExecution.Status.Should().Be(TourExecutionStatus.Active);
    }

    [Fact]
    public void Started_execution_is_active_with_its_start_position_and_start_time()
    {
        var tour = CreatePublishedTour();

        var execution = TourExecutionStarter.Start(WellKnownUsers.SecondExplorer, tour, true, null, StartPosition, StartedAt);

        execution.Status.Should().Be(TourExecutionStatus.Active);
        execution.TouristId.Should().Be(WellKnownUsers.SecondExplorer);
        execution.TourId.Should().Be(tour.Id);
        execution.StartPosition.Should().Be(StartPosition);
        execution.StartedAt.Should().Be(StartedAt);
        execution.EndedAt.Should().BeNull();
    }

    [Fact]
    public void Starting_a_tour_closes_the_other_execution_without_recent_activity_as_abandoned_at_its_last_activity()
    {
        var tour = CreatePublishedTour();
        var otherExecution = CreateExecutionWithoutRecentActivity(Guid.NewGuid());

        var execution = TourExecutionStarter.Start(WellKnownUsers.SecondExplorer, tour, true, otherExecution, StartPosition, ResumedAt);

        execution.Status.Should().Be(TourExecutionStatus.Active);
        otherExecution.Status.Should().Be(TourExecutionStatus.Abandoned);
        otherExecution.EndedAt.Should().Be(LastActivity);
    }

    [Fact]
    public void Continuing_a_tour_closes_the_other_execution_without_recent_activity_as_abandoned_at_its_last_activity()
    {
        var tour = CreatePublishedTour();
        var execution = CreateAbandonedExecution(tour);
        var otherExecution = CreateExecutionWithoutRecentActivity(Guid.NewGuid());

        TourExecutionStarter.Resume(tour, true, [execution], otherExecution, ResumePosition, ResumedAt);

        execution.Status.Should().Be(TourExecutionStatus.Active);
        otherExecution.Status.Should().Be(TourExecutionStatus.Abandoned);
        otherExecution.EndedAt.Should().Be(LastActivity);
    }

    [Fact]
    public void Tourist_with_another_active_execution_cannot_continue_a_tour()
    {
        var tour = CreatePublishedTour();
        var execution = CreateAbandonedExecution(tour);
        var otherExecution = new TourExecution(WellKnownUsers.SecondExplorer, Guid.NewGuid(), StartPosition, ResumedAt.AddHours(-1));

        var resume = () => TourExecutionStarter.Resume(tour, true, [execution], otherExecution, ResumePosition, ResumedAt);

        resume.Should().Throw<DomainException>();
        execution.Status.Should().Be(TourExecutionStatus.Abandoned);
        otherExecution.Status.Should().Be(TourExecutionStatus.Active);
    }

    [Fact]
    public void Only_the_last_execution_of_the_tourist_on_the_tour_can_be_continued()
    {
        var tour = CreatePublishedTour();
        var olderAbandoned = CreateAbandonedExecution(tour);
        var newerCompleted = new TourExecution(WellKnownUsers.SecondExplorer, tour.Id, StartPosition, LastActivity.AddMinutes(10));
        newerCompleted.RecordPosition(StartPosition, LastActivity.AddMinutes(20));
        newerCompleted.CompleteKeyPoint(tour.KeyPoints[0].Id, LastActivity.AddMinutes(20), false, 2);
        newerCompleted.RecordPosition(StartPosition, LastActivity.AddMinutes(30));
        newerCompleted.CompleteKeyPoint(tour.KeyPoints[1].Id, LastActivity.AddMinutes(30), true, 2);

        var resume = () => TourExecutionStarter.Resume(tour, true, [olderAbandoned, newerCompleted], null, ResumePosition, ResumedAt);

        resume.Should().Throw<DomainException>();
        olderAbandoned.Status.Should().Be(TourExecutionStatus.Abandoned);
        newerCompleted.Status.Should().Be(TourExecutionStatus.Completed);
    }
}
