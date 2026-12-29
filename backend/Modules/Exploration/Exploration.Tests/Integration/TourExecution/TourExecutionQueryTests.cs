using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Exploration.Application.TourExecution;
using Exploration.Application.Tours;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.TourExecution;

public class TourExecutionQueryTests : BaseIntegrationTest
{
    public TourExecutionQueryTests(ExplorationApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Active_execution_shows_its_tour_the_current_position_and_the_first_key_point()
    {
        var seeded = TourExecutionSeed.RecentOldTownOfTouristOnRecentOldTown;
        var position = TouristPositionSeed.TouristOnRecentOldTownAtDanubePark;
        var client = Factory.CreateClientFor(seeded.TouristId, "explorer");

        var active = await client.GetFromJsonAsync<ActiveTourExecutionDto>("/api/exploration/executions/active", JsonOptions);

        var firstKeyPoint = TourSeed.PublishedOldTown.FirstKeyPoint()!;
        active!.TourId.Should().Be(TourSeed.PublishedOldTown.Id);
        active.TourName.Should().Be(TourSeed.PublishedOldTown.Name);
        active.CurrentPosition.Should().Be(new LocationDto(position.Location.Latitude, position.Location.Longitude));
        active.NextKeyPoint.Should().Be(new NextKeyPointDto(
            firstKeyPoint.Name,
            new LocationDto(firstKeyPoint.Location.Latitude, firstKeyPoint.Location.Longitude)));
    }

    [Fact]
    public async Task Active_execution_shows_the_secret_only_of_its_completed_key_points()
    {
        var seeded = TourExecutionSeed.RecentFortressWithClockTowerCompletedOfTouristOnRecentFortress;
        var client = Factory.CreateClientFor(seeded.TouristId, "explorer");

        var body = await client.GetStringAsync("/api/exploration/executions/active");

        var keyPoints = TourSeed.PublishedFortressWithSecrets.KeyPoints;
        var active = JsonSerializer.Deserialize<ActiveTourExecutionDto>(body, JsonOptions)!;
        active.CompletedKeyPoints.Should().ContainSingle();
        active.CompletedKeyPoints[0].KeyPointId.Should().Be(keyPoints[0].Id);
        active.CompletedKeyPoints[0].Name.Should().Be(keyPoints[0].Name);
        active.CompletedKeyPoints[0].ReachedAt.Should().BeCloseTo(seeded.CompletedKeyPoints[0].ReachedAt, TimeSpan.FromMilliseconds(1));
        active.CompletedKeyPoints[0].Secret.Should().Be(keyPoints[0].Secret);
        active.NextKeyPoint.Name.Should().Be(keyPoints[1].Name);
        body.Should().NotContain(keyPoints[1].Secret!);
        body.Should().NotContain(keyPoints[2].Secret!);
    }

    [Fact]
    public async Task Execution_without_activity_for_more_than_a_day_is_not_shown_as_the_active_tour()
    {
        var stale = TourExecutionSeed.ActiveOldTownOfTouristOnOldTown;
        var client = Factory.CreateClientFor(stale.TouristId, "explorer");

        var response = await client.GetAsync("/api/exploration/executions/active");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Resume_offer_shows_the_reached_key_points_of_all_key_points_and_the_deadline_for_continuing()
    {
        var seeded = TourExecutionSeed.AbandonedTwoDaysAgoOldTownWithLibertySquareCompletedOfOldTownAbandoner;
        var client = Factory.CreateClientFor(seeded.TouristId, "explorer");

        var offer = await client.GetFromJsonAsync<ResumeOfferDto>($"/api/exploration/executions/tours/{seeded.TourId}/resume-offer", JsonOptions);

        offer!.CompletedKeyPointCount.Should().Be(seeded.CompletedKeyPoints.Count);
        offer.KeyPointCount.Should().Be(TourSeed.PublishedOldTown.KeyPoints.Count);
        offer.ResumableUntil.Should().BeCloseTo(seeded.ResumableUntil(), TimeSpan.FromMilliseconds(1));
    }

    [Fact]
    public async Task Resume_offer_for_an_execution_that_can_no_longer_be_continued_is_empty_rather_than_an_error()
    {
        var seeded = TourExecutionSeed.AbandonedTenDaysAgoOldTownOfLongAgoOldTownAbandoner;
        var client = Factory.CreateClientFor(seeded.TouristId, "explorer");

        var response = await client.GetAsync($"/api/exploration/executions/tours/{seeded.TourId}/resume-offer");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await response.Content.ReadAsStringAsync()).Should().BeEmpty();
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_a_resume_offer()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync($"/api/exploration/executions/tours/{TourSeed.PublishedOldTown.Id}/resume-offer");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_see_a_resume_offer()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync($"/api/exploration/executions/tours/{TourSeed.PublishedOldTown.Id}/resume-offer");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
