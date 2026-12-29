using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using FluentAssertions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Unit.TourExecutions;

public class ExplorationStatisticsTests
{
    private static readonly DateTime StartedAt = new(2026, 11, 17, 9, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Now = new(2026, 11, 20, 9, 0, 0, DateTimeKind.Utc);
    private static readonly Location StartPosition = new(45.2551, 19.8451);
    private static readonly Location DanubePark = new(45.2550, 19.8508);

    private static Tour CreateTour(List<string> tags) =>
        new(WellKnownUsers.Explorer, "Stari grad", new string('o', 100), TourDifficulty.Easy, tags, new GroupSize(1, 10));

    private static TourExecution CreateCompletedExecution(Tour tour, int minutesToFinish)
    {
        var execution = new TourExecution(WellKnownUsers.SecondExplorer, tour.Id, StartPosition, StartedAt);
        execution.RecordPosition(DanubePark, StartedAt.AddMinutes(minutesToFinish));
        execution.CompleteKeyPoint(Guid.NewGuid(), StartedAt.AddMinutes(minutesToFinish), true, 1);
        return execution;
    }

    private static TourExecution CreateAbandonedExecution(Tour tour)
    {
        var execution = new TourExecution(WellKnownUsers.SecondExplorer, tour.Id, StartPosition, StartedAt);
        execution.RecordPosition(DanubePark, StartedAt.AddMinutes(20));
        execution.Abandon();
        return execution;
    }

    private static TourExecution CreateExecutionWithoutActivityForMoreThanADay(Tour tour) =>
        new(WellKnownUsers.SecondExplorer, tour.Id, StartPosition, StartedAt);

    private static TourExecution CreateRecentlyActiveExecution(Tour tour)
    {
        var execution = new TourExecution(WellKnownUsers.SecondExplorer, tour.Id, StartPosition, Now.AddHours(-2));
        execution.RecordPosition(DanubePark, Now.AddHours(-1));
        return execution;
    }

    [Fact]
    public void Execution_without_activity_for_more_than_a_day_counts_as_abandoned_and_a_recently_active_one_counts_as_neither()
    {
        var tour = CreateTour(["grad"]);
        List<TourExecution> executions = [CreateExecutionWithoutActivityForMoreThanADay(tour), CreateRecentlyActiveExecution(tour)];

        var summary = ExplorationStatistics.Calculate(executions, [tour], Now);

        summary.Completed.Should().Be(0);
        summary.Abandoned.Should().Be(1);
    }

    [Theory]
    [InlineData(3, 1, 75)]
    [InlineData(1, 2, 100.0 / 3)]
    [InlineData(0, 2, 0)]
    [InlineData(0, 0, 0)]
    public void Completion_percentage_is_the_completed_executions_out_of_the_completed_and_abandoned_ones(int completedCount, int abandonedCount, double percentage)
    {
        var tour = CreateTour(["grad"]);
        var executions = new List<TourExecution> { CreateRecentlyActiveExecution(tour) };
        executions.AddRange(Enumerable.Range(0, completedCount).Select(_ => CreateCompletedExecution(tour, 60)));
        executions.AddRange(Enumerable.Range(0, abandonedCount).Select(_ => CreateAbandonedExecution(tour)));

        var summary = ExplorationStatistics.Calculate(executions, [tour], Now);

        summary.CompletionPercentage.Should().BeApproximately(percentage, 0.001);
    }

    [Fact]
    public void Distance_covered_is_the_sum_of_the_distances_of_all_executions()
    {
        var tour = CreateTour(["grad"]);
        List<TourExecution> executions =
        [
            CreateCompletedExecution(tour, 60),
            CreateAbandonedExecution(tour),
            CreateRecentlyActiveExecution(tour)
        ];

        var summary = ExplorationStatistics.Calculate(executions, [tour], Now);

        summary.DistanceCovered.Should().BeApproximately(executions.Sum(execution => execution.DistanceCovered()!.Value), 0.001);
    }

    [Fact]
    public void Average_duration_comes_only_from_completed_executions()
    {
        var tour = CreateTour(["grad"]);
        List<TourExecution> executions =
        [
            CreateCompletedExecution(tour, 60),
            CreateCompletedExecution(tour, 90),
            CreateAbandonedExecution(tour),
            CreateExecutionWithoutActivityForMoreThanADay(tour)
        ];

        var summary = ExplorationStatistics.Calculate(executions, [tour], Now);

        summary.AverageDuration.Should().Be(TimeSpan.FromMinutes(75));
    }

    [Fact]
    public void Without_completed_executions_there_is_no_average_duration_and_no_favourite_tag()
    {
        var tour = CreateTour(["grad"]);
        List<TourExecution> executions = [CreateAbandonedExecution(tour), CreateRecentlyActiveExecution(tour)];

        var summary = ExplorationStatistics.Calculate(executions, [tour], Now);

        summary.AverageDuration.Should().BeNull();
        summary.FavouriteTags.Should().BeEmpty();
    }

    // The wine tour is completed twice, so its tag leads; the city and history tags tie with the nature
    // tag and come first alphabetically; the abandoned architecture tour's tag does not count.
    [Fact]
    public void Favourite_tags_are_the_three_most_frequent_tags_of_the_tours_of_completed_executions()
    {
        var wine = CreateTour(["vino"]);
        var oldTown = CreateTour(["istorija", "grad"]);
        var nature = CreateTour(["priroda"]);
        var architecture = CreateTour(["arhitektura"]);
        List<TourExecution> executions =
        [
            CreateCompletedExecution(wine, 60),
            CreateCompletedExecution(wine, 60),
            CreateCompletedExecution(oldTown, 60),
            CreateCompletedExecution(nature, 60),
            CreateAbandonedExecution(architecture),
            CreateAbandonedExecution(architecture)
        ];

        var summary = ExplorationStatistics.Calculate(executions, [wine, oldTown, nature, architecture], Now);

        summary.FavouriteTags.Should().Equal("vino", "grad", "istorija");
    }
}
