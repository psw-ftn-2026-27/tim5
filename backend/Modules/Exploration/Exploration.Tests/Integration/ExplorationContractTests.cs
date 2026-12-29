using Exploration.Contracts;
using Exploration.Domain.TourExecutions;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration;

public class ExplorationContractTests : BaseIntegrationTest
{
    public ExplorationContractTests(ExplorationApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Current_position_of_a_user_is_the_one_they_marked()
    {
        var seeded = TouristPositionSeed.SecondExplorerAtLibertySquare;
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var position = await explorationApi.GetCurrentPositionAsync(WellKnownUsers.SecondExplorer);

        position.Should().Be(new UserPositionDto(seeded.Location.Latitude, seeded.Location.Longitude, seeded.MarkedAt));
    }

    [Fact]
    public async Task Current_position_of_a_user_who_never_marked_one_does_not_exist()
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var position = await explorationApi.GetCurrentPositionAsync(WellKnownUsers.Explorer);

        position.Should().BeNull();
    }

    [Fact]
    public async Task Only_published_tours_are_confirmed_among_the_requested_ones()
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var published = await explorationApi.GetPublishedAsync(
            [TourSeed.PublishedVineyards.Id, TourSeed.CityStroll.Id, TourSeed.ArchivedSalasi.Id, Guid.NewGuid()]);

        published.Should().BeEquivalentTo([TourSeed.PublishedVineyards.Id]);
    }

    [Fact]
    public async Task A_published_tour_requested_twice_is_confirmed_once()
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var published = await explorationApi.GetPublishedAsync([TourSeed.PublishedVineyards.Id, TourSeed.PublishedVineyards.Id]);

        published.Should().BeEquivalentTo([TourSeed.PublishedVineyards.Id]);
    }

    [Fact]
    public async Task No_requested_tours_confirm_no_published_tours()
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var published = await explorationApi.GetPublishedAsync([]);

        published.Should().BeEmpty();
    }

    [Fact]
    public async Task Only_archived_tours_are_unavailable_among_the_requested_ones()
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var unavailable = await explorationApi.GetUnavailableToursAsync(
            [TourSeed.ArchivedSalasi.Id, TourSeed.PublishedVineyards.Id, TourSeed.CityStroll.Id, Guid.NewGuid()]);

        unavailable.Should().BeEquivalentTo([TourSeed.ArchivedSalasi.Id]);
    }

    [Fact]
    public async Task A_tour_starts_at_its_first_key_point_in_order()
    {
        var tour = TourSeed.PublishedFortressWithSecrets;
        var firstKeyPoint = tour.KeyPoints.OrderBy(keyPoint => keyPoint.Order).First();
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var startLocations = await explorationApi.GetStartLocationsAsync([tour.Id]);

        startLocations.Should().BeEquivalentTo(new Dictionary<Guid, TourStartLocation>
        {
            [tour.Id] = new(tour.Id, firstKeyPoint.Location.Latitude, firstKeyPoint.Location.Longitude)
        });
    }

    [Fact]
    public async Task Tours_without_key_points_and_unknown_tours_have_no_start_location()
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var startLocations = await explorationApi.GetStartLocationsAsync([TourSeed.FortressWalk.Id, Guid.NewGuid()]);

        startLocations.Should().BeEmpty();
    }

    [Fact]
    public async Task Every_tourist_who_started_a_requested_tour_shows_whether_they_completed_it_and_their_rating()
    {
        var tourId = TourSeed.PublishedFortressWithSecrets.Id;
        var ratings = TourReviewSeed.All
            .Where(review => review.TourId == tourId)
            .ToDictionary(review => review.TouristId, review => review.Rating.Value);
        var expected = TourExecutionSeed.All
            .Where(execution => execution.TourId == tourId)
            .GroupBy(execution => execution.TouristId)
            .Select(executions => new TourUsageDto(
                tourId,
                executions.Key,
                executions.Any(execution => execution.Status == TourExecutionStatus.Completed),
                ratings.TryGetValue(executions.Key, out var rating) ? rating : null))
            .ToList();
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var usage = await explorationApi.GetTourUsageAsync([tourId, Guid.NewGuid()]);

        usage.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task No_requested_tours_have_no_usage()
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var usage = await explorationApi.GetTourUsageAsync([]);

        usage.Should().BeEmpty();
    }
}
