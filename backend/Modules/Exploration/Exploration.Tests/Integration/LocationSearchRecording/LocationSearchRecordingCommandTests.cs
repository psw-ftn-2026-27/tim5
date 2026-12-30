using System.Net;
using System.Net.Http.Json;
using Exploration.Application.TourBrowsing;
using Exploration.Domain.Tours;
using Exploration.Infrastructure.Persistence;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.LocationSearchRecording;

public class LocationSearchRecordingCommandTests : BaseIntegrationTest
{
    private const string Url = "/api/exploration/location-searches";

    public LocationSearchRecordingCommandTests(ExplorationApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Location_search_with_a_price_range_is_recorded_with_the_total_count_of_tours_meeting_every_criterion()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var center = TourSeed.PublishedFortressWithSecrets.FirstKeyPoint()!.Location;
        var maxPrice = TourProductSeed.PaidVineyards.Price.Value;
        var criteria = new TourSearchCriteriaDto(
            null, [TourDifficulty.Easy, TourDifficulty.Moderate], null, null,
            MinPrice: 0, MaxPrice: maxPrice, Latitude: center.Latitude, Longitude: center.Longitude, RadiusInKm: 8);
        var expectedCount = TourSeed.All
            .Where(tour => tour.Status == TourStatus.Published)
            .Where(tour => center.DistanceTo(tour.FirstKeyPoint()!.Location) / 1000 <= 8)
            .Where(tour => tour.Difficulty is TourDifficulty.Easy or TourDifficulty.Moderate)
            .Count(tour => TourProductSeed.All.Any(product => product.EntityId == tour.Id && product.Price.Value <= maxPrice));
        using var arrangeContext = Factory.CreateContext<ExplorationDbContext>();
        var searchCountBefore = arrangeContext.LocationSearches.Count();

        var response = await client.PostAsJsonAsync(Url, criteria, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.LocationSearches.Count().Should().Be(searchCountBefore + 1);
        var stored = assertContext.LocationSearches
            .Where(search => search.ExplorerId == WellKnownUsers.SecondExplorer)
            .OrderByDescending(search => search.SearchedAt)
            .First();
        stored.ResultCount.Should().Be(expectedCount);
        stored.Area.Center.Latitude.Should().Be(center.Latitude);
        stored.Area.Center.Longitude.Should().Be(center.Longitude);
        stored.Area.RadiusInKm.Should().Be(8);
        stored.Difficulties.Should().BeEquivalentTo([TourDifficulty.Easy, TourDifficulty.Moderate]);
        stored.Tags.Should().BeEmpty();
        stored.PriceRange!.Min.Should().Be(0);
        stored.PriceRange.Max.Should().Be(maxPrice);
        stored.UsedTitle.Should().BeFalse();
        stored.SearchedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
    }

    [Fact]
    public async Task Location_search_the_same_as_the_explorers_last_one_is_not_recorded_again()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var last = LocationSearchSeed.ExplorersLastSearchAroundLibertySquare;
        var criteria = new TourSearchCriteriaDto(
            null, last.Difficulties, last.Tags, [TransportMode.Walking],
            MinPrice: last.PriceRange!.Min, MaxPrice: last.PriceRange.Max,
            Latitude: last.Area.Center.Latitude, Longitude: last.Area.Center.Longitude, RadiusInKm: last.Area.RadiusInKm);
        using var arrangeContext = Factory.CreateContext<ExplorationDbContext>();
        var searchCountBefore = arrangeContext.LocationSearches.Count();

        var response = await client.PostAsJsonAsync(Url, criteria, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.LocationSearches.Count().Should().Be(searchCountBefore);
    }

    [Fact]
    public async Task Location_search_with_a_radius_of_zero_is_rejected_and_not_recorded()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var criteria = new TourSearchCriteriaDto(null, null, null, null, Latitude: 45.2551, Longitude: 19.8451, RadiusInKm: 0);
        using var arrangeContext = Factory.CreateContext<ExplorationDbContext>();
        var searchCountBefore = arrangeContext.LocationSearches.Count();

        var response = await client.PostAsJsonAsync(Url, criteria, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.LocationSearches.Count().Should().Be(searchCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_record_a_location_search()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync(Url, ValidCriteria(), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_record_a_location_search()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync(Url, ValidCriteria(), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private static TourSearchCriteriaDto ValidCriteria()
    {
        return new TourSearchCriteriaDto(null, null, null, null, Latitude: 45.2551, Longitude: 19.8451, RadiusInKm: 2);
    }
}
