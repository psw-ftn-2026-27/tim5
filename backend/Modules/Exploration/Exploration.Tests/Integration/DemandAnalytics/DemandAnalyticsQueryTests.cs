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

    public DemandAnalyticsQueryTests(ExplorationApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Author_gets_the_totals_of_a_circle_smaller_than_a_zone_and_the_highlighted_zone_with_all_its_searches()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var inZone = SearchesInSeededZone();
        var inCircle = inZone.Where(search => CircleCenter.DistanceTo(search.Area.Center) / 1000 <= 0.3).ToList();

        var demand = await client.GetFromJsonAsync<DemandDto>(DemandUrl(0.3), JsonOptions);

        inCircle.Count.Should().BeInRange(1, inZone.Count - 1);
        demand!.SearchCount.Should().Be(inCircle.Count);
        demand.AverageResultCount.Should().BeApproximately(inCircle.Average(search => search.ResultCount), 0.0001);
        demand.TopDifficulties.Should().Equal(TourDifficulty.Easy, TourDifficulty.Moderate);
        demand.TopTags.Should().Equal("salaš");
        demand.TopPriceRanges.Should().Equal(new PriceRangeDto(0, 300), new PriceRangeDto(100, 400));
        var zone = demand.HighlightedZones.Should().ContainSingle().Subject;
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
        var inZone = SearchesInSeededZone();
        var secondMonday = new DateTime(2026, 11, 9, 0, 0, 0, DateTimeKind.Utc);
        var thirdMonday = new DateTime(2026, 11, 16, 0, 0, 0, DateTimeKind.Utc);

        var demand = await client.GetFromJsonAsync<ZoneDemandDto>(ZoneUrl(), JsonOptions);

        demand!.SearchCount.Should().Be(inZone.Count);
        demand.TopTags.Should().Equal("jezero", "salaš", "biciklizam");
        demand.TopDifficulties.Should().Equal(TourDifficulty.Hard, TourDifficulty.Easy, TourDifficulty.Moderate);
        demand.Weeks.Should().Equal(
            new WeeklyDemandDto(new DateOnly(2026, 11, 3), new DateOnly(2026, 11, 8), inZone.Count(search => search.SearchedAt < secondMonday)),
            new WeeklyDemandDto(new DateOnly(2026, 11, 9), new DateOnly(2026, 11, 15), 0),
            new WeeklyDemandDto(new DateOnly(2026, 11, 16), new DateOnly(2026, 11, 22), inZone.Count(search => search.SearchedAt >= thirdMonday)));
    }

    [Fact]
    public async Task Demand_in_a_circle_with_a_radius_over_one_hundred_kilometres_is_rejected()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.GetAsync(DemandUrl(100.5));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_the_demand_in_an_area()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync(DemandUrl(0.3));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_see_the_demand_in_an_area()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync(DemandUrl(0.3));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_the_demand_in_a_zone()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync(ZoneUrl());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_see_the_demand_in_a_zone()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync(ZoneUrl());

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private static List<LocationSearch> SearchesInSeededZone()
    {
        return LocationSearchSeed.All.Where(search => Zone.Containing(search.Area.Center) == SeededZone).ToList();
    }

    private static string DemandUrl(double radiusInKm)
    {
        return string.Create(CultureInfo.InvariantCulture,
            $"{Url}?latitude={CircleCenter.Latitude}&longitude={CircleCenter.Longitude}&radiusInKm={radiusInKm}&{SeededPeriod}");
    }

    private static string ZoneUrl()
    {
        return $"{Url}/zones/{SeededZone.Row}/{SeededZone.Column}?{SeededPeriod}";
    }
}
