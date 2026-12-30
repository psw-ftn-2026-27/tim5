using Exploration.Domain.TourExecutions;
using Exploration.Domain.TourReviews;
using Exploration.Domain.Tours;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Unit.TourReviews;

public class TourReviewerTests
{
    private const int KeyPointCount = 20;
    private static readonly Guid Tourist = WellKnownUsers.SecondExplorer;
    private static readonly DateTime PublishedAt = new(2026, 11, 2, 9, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Now = new(2026, 11, 24, 9, 0, 0, DateTimeKind.Utc);
    private static readonly Rating FourStars = new(4);

    private static Tour CreatePublishedTour()
    {
        var tour = new Tour(WellKnownUsers.Explorer, "Stari grad", new string('o', 100), TourDifficulty.Easy, ["grad"], new GroupSize(1, 10));
        tour.AddTransportTime(TransportMode.Walking, 60);
        tour.AddKeyPoint("Trg", "Opis tačke.", Guid.NewGuid(), null, true, new Location(45.25, 19.84));
        tour.AddKeyPoint("Park", "Opis tačke.", Guid.NewGuid(), null, false, new Location(45.26, 19.85));
        tour.Publish(new Price(true, 0), PublishedAt);
        return tour;
    }

    private static Tour CreateArchivedTour()
    {
        var tour = CreatePublishedTour();
        tour.Archive();
        return tour;
    }

    // An execution of a tour with KeyPointCount key points, of which completedKeyPoints are completed.
    private static TourExecution CreateExecution(Tour tour, int completedKeyPoints, DateTime startedAt, DateTime lastActivity)
    {
        var execution = new TourExecution(Tourist, tour.Id, new Location(45.25, 19.84), startedAt);
        for (var index = 0; index < completedKeyPoints; index++)
        {
            execution.CompleteKeyPoint(Guid.NewGuid(), startedAt.AddMinutes(index + 1), false, KeyPointCount);
        }
        execution.RecordPosition(new Location(45.25, 19.84), lastActivity);
        return execution;
    }

    private static TourExecution CreateRecentHalfwayExecution(Tour tour) =>
        CreateExecution(tour, KeyPointCount / 2, Now.AddDays(-1), Now.AddHours(-20));

    private static TourReview CreateReview(Tour tour) =>
        new(tour.Id, Tourist, new Rating(3), "Lepa tura.", [], 50m, Now.AddDays(-2));

    [Fact]
    public void Tourist_who_has_not_purchased_the_tour_cannot_review_it()
    {
        var tour = CreatePublishedTour();
        List<TourExecution> executions = [CreateRecentHalfwayExecution(tour)];

        var writing = () => TourReviewer.Write(Tourist, tour, false, executions, false, FourStars, "Lepa tura.", [], Now);

        writing.Should().Throw<DomainException>();
    }

    [Fact]
    public void Highest_completion_of_any_execution_counts_so_forty_percent_in_an_older_execution_is_enough_despite_ten_in_a_newer_one()
    {
        var tour = CreatePublishedTour();
        List<TourExecution> executions =
        [
            CreateExecution(tour, 8, Now.AddDays(-3), Now.AddDays(-3).AddHours(1)),
            CreateExecution(tour, 2, Now.AddDays(-1), Now.AddDays(-1).AddHours(1))
        ];

        var review = TourReviewer.Write(Tourist, tour, true, executions, false, FourStars, "Lepa tura.", [], Now);

        review.CompletionPercentage.Should().Be(40m);
    }

    [Fact]
    public void Completion_of_exactly_thirty_five_percent_is_not_enough_to_review_the_tour()
    {
        var tour = CreatePublishedTour();
        List<TourExecution> executions = [CreateExecution(tour, 7, Now.AddDays(-1), Now.AddHours(-20))];

        var writing = () => TourReviewer.Write(Tourist, tour, true, executions, false, FourStars, "Lepa tura.", [], Now);

        writing.Should().Throw<DomainException>();
    }

    [Fact]
    public void Review_cannot_be_written_when_more_than_seven_days_passed_since_the_last_activity_of_the_last_started_execution()
    {
        var tour = CreatePublishedTour();
        List<TourExecution> executions = [CreateExecution(tour, 10, Now.AddDays(-8), Now.AddDays(-7).AddMinutes(-1))];

        var writing = () => TourReviewer.Write(Tourist, tour, true, executions, false, FourStars, "Lepa tura.", [], Now);

        writing.Should().Throw<DomainException>();
    }

    [Fact]
    public void Review_cannot_be_edited_when_more_than_seven_days_passed_since_the_last_activity_of_the_last_started_execution()
    {
        var tour = CreatePublishedTour();
        var review = CreateReview(tour);
        List<TourExecution> executions = [CreateExecution(tour, 10, Now.AddDays(-8), Now.AddDays(-7).AddMinutes(-1))];

        var editing = () => TourReviewer.Edit(review, tour, true, executions, new Rating(5), "Promenjen utisak.", [], Now);

        editing.Should().Throw<DomainException>();
        review.Comment.Should().Be("Lepa tura.");
    }

    [Fact]
    public void Tourist_who_already_reviewed_the_tour_cannot_write_another_review()
    {
        var tour = CreatePublishedTour();
        List<TourExecution> executions = [CreateRecentHalfwayExecution(tour)];

        var writing = () => TourReviewer.Write(Tourist, tour, true, executions, true, FourStars, "Lepa tura.", [], Now);

        writing.Should().Throw<DomainException>();
    }

    [Fact]
    public void Archived_tour_cannot_be_reviewed()
    {
        var tour = CreateArchivedTour();
        List<TourExecution> executions = [CreateRecentHalfwayExecution(tour)];

        var writing = () => TourReviewer.Write(Tourist, tour, true, executions, false, FourStars, "Lepa tura.", [], Now);

        writing.Should().Throw<DomainException>();
    }

    [Fact]
    public void New_review_keeps_the_highest_completion_of_the_tourists_executions()
    {
        var tour = CreatePublishedTour();
        List<TourExecution> executions =
        [
            CreateExecution(tour, 12, Now.AddDays(-4), Now.AddDays(-4).AddHours(1)),
            CreateExecution(tour, 15, Now.AddDays(-3), Now.AddDays(-3).AddHours(1)),
            CreateExecution(tour, 9, Now.AddDays(-1), Now.AddHours(-20))
        ];

        var review = TourReviewer.Write(Tourist, tour, true, executions, false, FourStars, "Lepa tura.", [], Now);

        review.CompletionPercentage.Should().Be(75m);
        review.CreatedAt.Should().Be(Now);
    }
}
