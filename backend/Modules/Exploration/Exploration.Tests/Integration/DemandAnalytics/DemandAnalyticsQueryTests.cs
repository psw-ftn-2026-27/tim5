using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using Exploration.Application.DemandAnalytics;
using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.DemandAnalytics;

public class DemandAnalyticsQueryTests : BaseIntegrationTest
{
    private const string Url = "/api/exploration/location-searches/demand";
    private const string SeededPeriod = "from=2026-11-03&to=2026-11-22";

    private static readonly Location CircleCenter = LocationSearchSeed.FirstWeekFirstSearchInTheSouthWest.Area.Center;
    private static readonly Zone SeededZone = Zone.Containing(CircleCenter);
    private static readonly Location CoveredCircleCenter = LocationSearchSeed.FirstSearchBeforeTheFarmsteadsTour.Area.Center;
    private static readonly Zone CoveredZone = TourSeed.PublishedMidNovemberFarmsteads.StartZone()!;

    public DemandAnalyticsQueryTests(ExplorationApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Author_gets_the_totals_of_a_circle_smaller_than_a_zone_and_the_highlighted_zone_with_all_its_searches()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var inZone = SearchesIn(SeededZone);
        var inCircle = inZone.Where(search => CircleCenter.DistanceTo(search.Area.Center) / 1000 <= 0.3).ToList();

        var demand = await client.GetFromJsonAsync<DemandDto>(DemandUrl(CircleCenter, 0.3), JsonOptions);

        inCircle.Count.Should().BeInRange(1, inZone.Count - 1);
        demand!.SearchCount.Should().Be(inCircle.Count);
        demand.AverageResultCount.Should().BeApproximately(inCircle.Average(search => search.ResultCount), 0.0001);
        demand.TopDifficulties.Should().Equal(TourDifficulty.Easy, TourDifficulty.Moderate);
        demand.TopTags.Should().Equal("salaš");
        demand.TopPriceRanges.Should().Equal(new PriceRangeDto(0, 300), new PriceRangeDto(100, 400));
        var zone = demand.Zones.Should().ContainSingle().Subject;
        zone.Status.Should().Be(ZoneStatus.Highlighted);
        zone.Row.Should().Be(SeededZone.Row);
        zone.Column.Should().Be(SeededZone.Column);
        zone.SearchCount.Should().Be(inZone.Count);
        zone.AverageResultCount.Should().BeApproximately(inZone.Average(search => search.ResultCount), 0.0001);
        CircleCenter.Latitude.Should().BeInRange(zone.Bounds.MinLatitude, zone.Bounds.MaxLatitude);
        CircleCenter.Longitude.Should().BeInRange(zone.Bounds.MinLongitude, zone.Bounds.MaxLongitude);
    }

    [Fact]
    public async Task Author_gets_the_search_count_and_the_weekly_trend_of_a_zone()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var inZone = SearchesIn(SeededZone);
        var secondMonday = new DateTime(2026, 11, 9, 0, 0, 0, DateTimeKind.Utc);
        var thirdMonday = new DateTime(2026, 11, 16, 0, 0, 0, DateTimeKind.Utc);
        var bounds = SeededZone.Bounds();

        var demand = await client.GetFromJsonAsync<ZoneDemandDto>(ZoneUrl(SeededZone), JsonOptions);

        demand!.Bounds.Should().Be(new GeoBoundsDto(bounds.MinLatitude, bounds.MaxLatitude, bounds.MinLongitude, bounds.MaxLongitude));
        demand.SearchCount.Should().Be(inZone.Count);
        demand.TopTags.Should().Equal("jezero", "salaš", "biciklizam");
        demand.TopDifficulties.Should().Equal(TourDifficulty.Hard, TourDifficulty.Easy, TourDifficulty.Moderate);
        demand.Weeks.Should().Equal(
            new WeeklyDemandDto(new DateOnly(2026, 11, 3), new DateOnly(2026, 11, 8), inZone.Count(search => search.SearchedAt < secondMonday)),
            new WeeklyDemandDto(new DateOnly(2026, 11, 9), new DateOnly(2026, 11, 15), 0),
            new WeeklyDemandDto(new DateOnly(2026, 11, 16), new DateOnly(2026, 11, 22), inZone.Count(search => search.SearchedAt >= thirdMonday)));
    }

    [Fact]
    public async Task Author_gets_a_covered_zone_with_the_searches_before_and_after_publishing_even_when_its_tour_starts_outside_the_circle()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var tour = TourSeed.PublishedMidNovemberFarmsteads;
        var inZone = SearchesIn(CoveredZone);

        var demand = await client.GetFromJsonAsync<DemandDto>(DemandUrl(CoveredCircleCenter, 0.3), JsonOptions);

        CoveredCircleCenter.DistanceTo(tour.FirstKeyPoint()!.Location).Should().BeGreaterThan(300);
        var zone = demand!.Zones.Should().ContainSingle().Subject;
        zone.Status.Should().Be(ZoneStatus.Covered);
        zone.Row.Should().Be(CoveredZone.Row);
        zone.Column.Should().Be(CoveredZone.Column);
        zone.SearchCount.Should().Be(inZone.Count);
        zone.PublishedAt.Should().Be(tour.PublishedAt);
        zone.SearchCountBefore.Should().Be(inZone.Count(search => search.SearchedAt < tour.PublishedAt));
        zone.SearchCountAfter.Should().Be(inZone.Count(search => search.SearchedAt >= tour.PublishedAt));
    }

    [Fact]
    public async Task Author_gets_the_tour_that_covered_a_zone_with_the_searches_before_and_after_its_publishing()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var tour = TourSeed.PublishedMidNovemberFarmsteads;
        var inZone = SearchesIn(CoveredZone);

        var demand = await client.GetFromJsonAsync<ZoneDemandDto>(ZoneUrl(CoveredZone), JsonOptions);

        demand!.Coverage.Should().Be(new ZoneCoverageDto(
            tour.Name,
            tour.PublishedAt!.Value,
            inZone.Count(search => search.SearchedAt < tour.PublishedAt),
            inZone.Count(search => search.SearchedAt >= tour.PublishedAt)));
    }

    [Fact]
    public async Task Demand_in_a_circle_with_a_radius_over_one_hundred_kilometres_is_rejected()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.GetAsync(DemandUrl(CircleCenter, 100.5));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_the_demand_in_an_area()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync(DemandUrl(CircleCenter, 0.3));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_see_the_demand_in_an_area()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync(DemandUrl(CircleCenter, 0.3));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_the_demand_in_a_zone()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync(ZoneUrl(SeededZone));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_see_the_demand_in_a_zone()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync(ZoneUrl(SeededZone));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private static List<LocationSearch> SearchesIn(Zone zone)
    {
        return LocationSearchSeed.All.Where(search => Zone.Containing(search.Area.Center) == zone).ToList();
    }

    private static string DemandUrl(Location center, double radiusInKm)
    {
        return string.Create(CultureInfo.InvariantCulture,
            $"{Url}?latitude={center.Latitude}&longitude={center.Longitude}&radiusInKm={radiusInKm}&{SeededPeriod}");
    }

    private static string ZoneUrl(Zone zone)
    {
        return $"{Url}/zones/{zone.Row}/{zone.Column}?{SeededPeriod}";
    }
}
