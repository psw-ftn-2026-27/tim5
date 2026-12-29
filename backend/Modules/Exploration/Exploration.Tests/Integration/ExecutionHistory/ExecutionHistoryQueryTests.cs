using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Exploration.Application.ExecutionHistory;
using Exploration.Application.Tours;
using Exploration.Domain.TourExecutions;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Shared.Domain;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.ExecutionHistory;

public class ExecutionHistoryQueryTests : BaseIntegrationTest
{
    public ExecutionHistoryQueryTests(ExplorationApiFactory factory) : base(factory) { }

    public static TheoryData<Guid, TourExecutionStatus> ActiveExecutionsByActivity => new()
    {
        { TourExecutionSeed.ActiveFortressWithClockTowerCompletedOfTouristOnFortress.Id, TourExecutionStatus.Abandoned },
        { TourExecutionSeed.RecentHalfOfOldTownOfReviewerWithoutReview.Id, TourExecutionStatus.Active }
    };

    [Fact]
    public async Task History_shows_only_the_executions_of_the_tourist_newest_first()
    {
        var touristId = TourExecutionSeed.CompletedFortressOfTouristWhoFinished.TouristId;
        var client = Factory.CreateClientFor(touristId, "explorer");

        var history = await client.GetFromJsonAsync<PageResult<ExecutionHistoryItemDto>>("/api/exploration/executions", JsonOptions);

        history!.Items.Select(item => item.Id).Should().Equal(TourExecutionSeed.All
            .Where(execution => execution.TouristId == touristId)
            .OrderByDescending(execution => execution.StartedAt)
            .Select(execution => execution.Id));
    }

    [Theory]
    [MemberData(nameof(ActiveExecutionsByActivity))]
    public async Task Active_execution_without_activity_for_more_than_a_day_is_shown_as_abandoned_and_a_recent_one_as_active_both_lasting_until_their_last_activity(Guid executionId, TourExecutionStatus status)
    {
        var seeded = TourExecutionSeed.All.Single(execution => execution.Id == executionId);
        var client = Factory.CreateClientFor(seeded.TouristId, "explorer");

        var history = await client.GetFromJsonAsync<PageResult<ExecutionHistoryItemDto>>("/api/exploration/executions", JsonOptions);

        var item = history!.Items.Single(listed => listed.Id == executionId);
        item.Status.Should().Be(status);
        item.DurationInMinutes.Should().BeApproximately((seeded.LastActivity - seeded.StartedAt).TotalMinutes, 0.001);
    }

    [Fact]
    public async Task Abandoned_execution_shows_its_actual_path_the_reached_key_points_and_the_missed_ones_without_their_secrets()
    {
        var seeded = TourExecutionSeed.AbandonedFortressWithClockTowerCompletedOfBuyerWhoAbandoned;
        var client = Factory.CreateClientFor(seeded.TouristId, "explorer");

        var body = await client.GetStringAsync($"/api/exploration/executions/{seeded.Id}");

        var keyPoints = TourSeed.PublishedFortressWithSecrets.KeyPoints;
        var execution = JsonSerializer.Deserialize<ExecutionDetailsDto>(body, JsonOptions)!;
        execution.Status.Should().Be(TourExecutionStatus.Abandoned);
        execution.ActualPath.Should().ContainSingle()
            .Which.Should().Equal(seeded.RecordedPositions.Select(recorded => ToDto(recorded.Location)));
        execution.ReachedKeyPoints.Should().Equal(new ReachedKeyPointDto(
            keyPoints[0].Id,
            keyPoints[0].Name,
            ToDto(keyPoints[0].Location),
            seeded.CompletedKeyPoints[0].ReachedAt));
        execution.MissedKeyPoints.Should().Equal(
            new MissedKeyPointDto(keyPoints[1].Id, keyPoints[1].Name, ToDto(keyPoints[1].Location)),
            new MissedKeyPointDto(keyPoints[2].Id, keyPoints[2].Name, ToDto(keyPoints[2].Location)));
        body.Should().NotContain(keyPoints[1].Secret!);
        body.Should().NotContain(keyPoints[2].Secret!);
    }

    // The list and the view of the same execution agree with the seeded aggregate: the duration leaves
    // out the pause, and the execution can be continued.
    [Fact]
    public async Task History_shows_a_continued_execution_lasting_without_its_pause_and_marked_as_one_that_can_be_continued()
    {
        var seeded = TourExecutionSeed.ContinuedAndAbandonedAgainOldTownOfTouristWhoPaused;
        var client = Factory.CreateClientFor(seeded.TouristId, "explorer");

        var history = await client.GetFromJsonAsync<PageResult<ExecutionHistoryItemDto>>("/api/exploration/executions", JsonOptions);

        var item = history!.Items.Single(listed => listed.Id == seeded.Id);
        item.DurationInMinutes.Should().BeApproximately(seeded.Duration().TotalMinutes, 0.001);
        item.CanBeContinued.Should().BeTrue();
    }

    [Fact]
    public async Task Continued_execution_lasts_without_its_pause_can_be_continued_and_shows_its_path_in_two_parts()
    {
        var seeded = TourExecutionSeed.ContinuedAndAbandonedAgainOldTownOfTouristWhoPaused;
        var client = Factory.CreateClientFor(seeded.TouristId, "explorer");

        var execution = await client.GetFromJsonAsync<ExecutionDetailsDto>($"/api/exploration/executions/{seeded.Id}", JsonOptions);

        execution!.DurationInMinutes.Should().BeApproximately(seeded.Duration().TotalMinutes, 0.001);
        execution.CanBeContinued.Should().BeTrue();
        execution.TourId.Should().Be(seeded.TourId);
        execution.ActualPath.Should().HaveCount(2);
        execution.ActualPath[0].Should().Equal(seeded.PathParts()[0].Select(recorded => ToDto(recorded.Location)));
        execution.ActualPath[1].Should().Equal(seeded.PathParts()[1].Select(recorded => ToDto(recorded.Location)));
    }

    [Fact]
    public async Task Completed_execution_shows_the_planned_path_and_no_missed_key_point()
    {
        var seeded = TourExecutionSeed.CompletedFortressOfTouristWhoFinished;
        var client = Factory.CreateClientFor(seeded.TouristId, "explorer");

        var execution = await client.GetFromJsonAsync<ExecutionDetailsDto>($"/api/exploration/executions/{seeded.Id}", JsonOptions);

        execution!.PlannedPath.Should().Equal(TourSeed.PublishedFortressWithSecrets.KeyPoints
            .OrderBy(keyPoint => keyPoint.Order)
            .Select(keyPoint => ToDto(keyPoint.Location)));
        execution.MissedKeyPoints.Should().BeEmpty();
    }

    [Fact]
    public async Task Active_execution_shows_neither_the_planned_path_nor_the_remaining_key_points()
    {
        var seeded = TourExecutionSeed.RecentHalfOfOldTownOfReviewerWithoutReview;
        var client = Factory.CreateClientFor(seeded.TouristId, "explorer");

        var body = await client.GetStringAsync($"/api/exploration/executions/{seeded.Id}");

        var remaining = TourSeed.PublishedOldTown.KeyPoints[1];
        var execution = JsonSerializer.Deserialize<ExecutionDetailsDto>(body, JsonOptions)!;
        execution.Status.Should().Be(TourExecutionStatus.Active);
        execution.PlannedPath.Should().BeEmpty();
        execution.MissedKeyPoints.Should().BeEmpty();
        body.Should().NotContain(remaining.Name);
    }

    [Fact]
    public async Task Execution_of_another_tourist_does_not_exist()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.GetAsync($"/api/exploration/executions/{TourExecutionSeed.AbandonedFortressWithClockTowerCompletedOfBuyerWhoAbandoned.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_an_execution_history()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync("/api/exploration/executions");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_see_an_execution_history()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync("/api/exploration/executions");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_an_execution()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync($"/api/exploration/executions/{TourExecutionSeed.CompletedFortressOfTouristWhoFinished.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_see_an_execution()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync($"/api/exploration/executions/{TourExecutionSeed.CompletedFortressOfTouristWhoFinished.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    // The tourist has a completed, an abandoned and an active execution, and other tourists have executions on the same tours.
    [Fact]
    public async Task Statistics_cover_only_the_executions_of_the_tourist()
    {
        var touristId = TourExecutionSeed.CompletedFortressOfTouristWhoFinished.TouristId;
        var client = Factory.CreateClientFor(touristId, "explorer");

        var statistics = await client.GetFromJsonAsync<ExplorationStatisticsDto>("/api/exploration/executions/statistics", JsonOptions);

        var now = DateTime.UtcNow;
        var executions = TourExecutionSeed.All.Where(execution => execution.TouristId == touristId).ToList();
        var completed = executions.Where(execution => execution.Status == TourExecutionStatus.Completed).ToList();
        var abandoned = executions.Count(execution => execution.IsAbandonedAt(now));
        statistics!.Completed.Should().Be(completed.Count);
        statistics.Abandoned.Should().Be(abandoned);
        statistics.CompletionPercentage.Should().BeApproximately(completed.Count * 100.0 / (completed.Count + abandoned), 0.001);
        statistics.DistanceCoveredInKilometers.Should().BeApproximately(
            executions.Sum(execution => execution.DistanceCovered() ?? 0) / 1000, 0.000001);
        statistics.AverageDurationInMinutes.Should().BeApproximately(
            completed.Average(execution => execution.Duration().TotalMinutes), 0.001);
        statistics.FavouriteTags.Should().BeEquivalentTo(TourSeed.All
            .Where(tour => completed.Any(execution => execution.TourId == tour.Id))
            .SelectMany(tour => tour.Tags)
            .Distinct());
    }

    [Fact]
    public async Task Tourist_without_executions_sees_zeros_without_an_average_duration_or_favourite_tags()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var statistics = await client.GetFromJsonAsync<ExplorationStatisticsDto>("/api/exploration/executions/statistics", JsonOptions);

        statistics!.Completed.Should().Be(0);
        statistics.Abandoned.Should().Be(0);
        statistics.CompletionPercentage.Should().Be(0);
        statistics.DistanceCoveredInKilometers.Should().Be(0);
        statistics.AverageDurationInMinutes.Should().BeNull();
        statistics.FavouriteTags.Should().BeEmpty();
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_exploration_statistics()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync("/api/exploration/executions/statistics");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_see_exploration_statistics()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync("/api/exploration/executions/statistics");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private static LocationDto ToDto(Domain.Tours.Location location)
    {
        return new LocationDto(location.Latitude, location.Longitude);
    }
}
