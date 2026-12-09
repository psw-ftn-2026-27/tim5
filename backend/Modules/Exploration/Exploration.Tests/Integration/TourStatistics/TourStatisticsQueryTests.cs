using System.Net;
using System.Net.Http.Json;
using Exploration.Application.TourStatistics;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.TourStatistics;

public class TourStatisticsQueryTests : BaseIntegrationTest
{
    public TourStatisticsQueryTests(ExplorationApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Author_gets_the_statistics_of_their_published_tour_from_its_stored_executions_and_key_points()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var seeded = TourSeed.PublishedFortressWithSecrets;

        var statistics = await client.GetFromJsonAsync<TourExecutionStatisticsDto>(
            $"/api/exploration/tours/mine/{seeded.Id}/statistics", JsonOptions);

        var clockTower = seeded.KeyPoints[0];
        statistics!.TourId.Should().Be(seeded.Id);
        statistics.Started.Should().Be(TourExecutionSeed.All.Count(execution => execution.TourId == seeded.Id));
        statistics.Places.Select(place => place.KeyPointId).Should().Equal(
            [null, .. seeded.KeyPoints.OrderBy(keyPoint => keyPoint.Order).Select(keyPoint => (Guid?)keyPoint.Id)]);
        statistics.Places.Single(place => place.KeyPointId == clockTower.Id).Reached.Should().Be(
            TourExecutionSeed.All.Count(execution => execution.CompletedKeyPoints.Any(completed => completed.KeyPointId == clockTower.Id)));
        statistics.Places.Where(place => place.IsHighlighted).Select(place => place.KeyPointId).Should().Equal(clockTower.Id);
    }

    [Fact]
    public async Task Tour_of_another_author_does_not_exist_for_its_statistics()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.GetAsync($"/api/exploration/tours/mine/{TourSeed.PublishedFortressWithSecrets.Id}/statistics");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_tour_statistics()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync($"/api/exploration/tours/mine/{TourSeed.PublishedFortressWithSecrets.Id}/statistics");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_see_tour_statistics()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync($"/api/exploration/tours/mine/{TourSeed.PublishedFortressWithSecrets.Id}/statistics");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
