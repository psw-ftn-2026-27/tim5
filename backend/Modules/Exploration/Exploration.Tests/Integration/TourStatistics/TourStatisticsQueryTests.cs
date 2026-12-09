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
    public async Task Author_gets_only_the_months_with_ratings_oldest_first_each_with_the_average_of_ratings_given_in_it_and_a_changed_rating_stays_in_its_month()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var tourId = TourSeed.PublishedFortressWithSecrets.Id;
        var expected = TourReviewSeed.All
            .Where(review => review.TourId == tourId)
            .GroupBy(review => new { review.CreatedAt.Year, review.CreatedAt.Month })
            .OrderBy(group => group.Key.Year)
            .ThenBy(group => group.Key.Month)
            .Select(group => new MonthlyRatingDto(group.Key.Year, group.Key.Month, group.Average(review => review.Rating.Value)))
            .ToList();

        var months = await client.GetFromJsonAsync<List<MonthlyRatingDto>>(
            $"/api/exploration/tours/mine/{tourId}/statistics/ratings", JsonOptions);

        months.Should().Equal(expected);
    }

    [Fact]
    public async Task Author_gets_no_months_for_their_tour_without_ratings()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var months = await client.GetFromJsonAsync<List<MonthlyRatingDto>>(
            $"/api/exploration/tours/mine/{TourSeed.PublishedVineyards.Id}/statistics/ratings", JsonOptions);

        months.Should().BeEmpty();
    }

    [Fact]
    public async Task Tour_of_another_author_does_not_exist_for_its_ratings_by_month()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.GetAsync($"/api/exploration/tours/mine/{TourSeed.PublishedFortressWithSecrets.Id}/statistics/ratings");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_the_ratings_by_month()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync($"/api/exploration/tours/mine/{TourSeed.PublishedFortressWithSecrets.Id}/statistics/ratings");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_see_the_ratings_by_month()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync($"/api/exploration/tours/mine/{TourSeed.PublishedFortressWithSecrets.Id}/statistics/ratings");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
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
