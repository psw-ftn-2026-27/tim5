using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;
using FluentAssertions;
using Xunit;

namespace Exploration.Tests.Unit.LocationSearches;

public class DemandAnalysisTests
{
    private static readonly DateTime SearchedAt = new(2026, 11, 10, 9, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime PublishedAt = new(2026, 11, 12, 10, 0, 0, DateTimeKind.Utc);
    private static readonly Period November = new(new DateOnly(2026, 11, 1), new DateOnly(2026, 11, 30));
    private static readonly Zone CentralZone = Zone.Containing(new Location(45.3015, 19.8056));
    private static readonly Zone NorthernZone = new(CentralZone.Row + 1, CentralZone.Column);
    private static readonly Zone NorthEasternZone = new(CentralZone.Row + 1, CentralZone.Column + 1);

    [Theory]
    [InlineData(9, 0)]
    [InlineData(10, 1)]
    public void Zone_is_highlighted_from_ten_searches_on(int searchCount, int expectedHighlighted)
    {
        var searches = SearchesAt(CenterOf(CentralZone), searchCount, 0);

        var demand = DemandAnalysis.Analyze(AreaAroundCentralZone(), November, searches, []);

        demand.Zones.Should().HaveCount(expectedHighlighted);
    }

    [Theory]
    [InlineData(3, 0)]
    [InlineData(2, 1)]
    public void Zone_is_highlighted_only_when_its_searches_found_fewer_than_three_tours_on_average(int lastResultCount, int expectedHighlighted)
    {
        List<LocationSearch> searches =
        [
            .. SearchesAt(CenterOf(CentralZone), 9, 3),
            .. SearchesAt(CenterOf(CentralZone), 1, lastResultCount)
        ];

        var demand = DemandAnalysis.Analyze(AreaAroundCentralZone(), November, searches, []);

        demand.Zones.Should().HaveCount(expectedHighlighted);
    }

    [Fact]
    public void Search_by_title_counts_neither_in_the_area_nor_in_its_zones()
    {
        List<LocationSearch> searches =
        [
            .. SearchesAt(CenterOf(CentralZone), 10, 1),
            SearchByTitleAt(CenterOf(CentralZone))
        ];

        var demand = DemandAnalysis.Analyze(AreaAroundCentralZone(), November, searches, []);

        demand.SearchCount.Should().Be(10);
        demand.AverageResultCount.Should().Be(1);
        demand.TopTags.Should().BeEmpty();
        demand.Zones.Should().Equal(new ZoneDemand(CentralZone, 10, 1, null));
    }

    [Fact]
    public void Zone_on_the_edge_of_the_circle_has_the_numbers_of_the_whole_zone_while_the_totals_cover_only_the_circle()
    {
        List<LocationSearch> searches =
        [
            .. SearchesAt(CenterOf(CentralZone), 4, 5),
            .. SearchesAt(CenterOf(NorthernZone), 10, 1)
        ];

        var demand = DemandAnalysis.Analyze(AreaAroundCentralZone(), November, searches, []);

        demand.SearchCount.Should().Be(4);
        demand.AverageResultCount.Should().Be(5);
        demand.Zones.Should().Equal(new ZoneDemand(NorthernZone, 10, 1, null));
    }

    [Fact]
    public void Zone_the_circle_does_not_touch_is_left_out_even_with_enough_unsuccessful_searches()
    {
        var searches = SearchesAt(CenterOf(NorthEasternZone), 10, 0);

        var demand = DemandAnalysis.Analyze(AreaAroundCentralZone(), November, searches, []);

        demand.Zones.Should().BeEmpty();
    }

    [Theory]
    [InlineData(45.3015, 19.8056)]
    [InlineData(-33.4489, -70.6693)]
    public void Search_exactly_on_the_edge_between_two_zones_counts_in_only_one_of_them(double latitude, double longitude)
    {
        var bounds = Zone.Containing(new Location(latitude, longitude)).Bounds();
        var corner = new Location(bounds.MaxLatitude, bounds.MaxLongitude);
        var searches = SearchesAt(corner, 10, 0);

        var demand = DemandAnalysis.Analyze(new SearchArea(corner, 1), November, searches, []);

        demand.Zones.Should().ContainSingle().Which.SearchCount.Should().Be(10);
    }

    [Fact]
    public void Three_most_used_values_are_kept_and_the_alphabetical_order_decides_between_equally_used_ones()
    {
        List<LocationSearch> searches =
        [
            SearchWithFilters([TourDifficulty.Moderate, TourDifficulty.Hard], ["vino", "reka"], new PriceRange(0, 500)),
            SearchWithFilters([TourDifficulty.Moderate, TourDifficulty.Easy], ["vino", "grad"], new PriceRange(0, 500)),
            SearchWithFilters([], ["priroda"], new PriceRange(300, null)),
            SearchWithFilters([], [], new PriceRange(100, 200)),
            SearchWithFilters([], [], new PriceRange(null, 900)),
            SearchWithFilters([], [], null)
        ];

        var demand = DemandAnalysis.Analyze(AreaAroundCentralZone(), November, searches, []);

        demand.TopDifficulties.Should().Equal(TourDifficulty.Moderate, TourDifficulty.Easy, TourDifficulty.Hard);
        demand.TopTags.Should().Equal("vino", "grad", "priroda");
        demand.TopPriceRanges.Should().Equal(new PriceRange(0, 500), new PriceRange(null, 900), new PriceRange(100, 200));
    }

    [Fact]
    public void Area_without_searches_has_a_count_of_zero_no_average_and_no_zones()
    {
        var demand = DemandAnalysis.Analyze(AreaAroundCentralZone(), November, [], []);

        demand.SearchCount.Should().Be(0);
        demand.AverageResultCount.Should().BeNull();
        demand.Zones.Should().BeEmpty();
    }

    [Fact]
    public void Zone_details_leave_out_a_search_from_the_neighbouring_zone()
    {
        List<LocationSearch> searches =
        [
            .. SearchesAt(CenterOf(CentralZone), 2, 1),
            .. SearchesAt(new Location(CentralZone.Bounds().MaxLatitude, CenterOf(CentralZone).Longitude), 1, 1)
        ];

        var demand = DemandAnalysis.AnalyzeZone(CentralZone, November, searches, []);

        demand.SearchCount.Should().Be(2);
    }

    [Fact]
    public void Zone_details_leave_out_a_search_by_title()
    {
        List<LocationSearch> searches =
        [
            .. SearchesAt(CenterOf(CentralZone), 2, 1),
            SearchByTitleAt(CenterOf(CentralZone))
        ];

        var demand = DemandAnalysis.AnalyzeZone(CentralZone, November, searches, []);

        demand.SearchCount.Should().Be(2);
        demand.TopTags.Should().BeEmpty();
        demand.Weeks.Sum(weekly => weekly.SearchCount).Should().Be(2);
    }

    [Fact]
    public void Zone_trend_has_every_week_from_monday_with_zero_for_a_week_without_searches_and_incomplete_first_and_last_weeks()
    {
        var wednesdayToTuesday = new Period(new DateOnly(2026, 11, 4), new DateOnly(2026, 11, 17));
        List<LocationSearch> searches =
        [
            SearchOn(new DateTime(2026, 11, 4, 0, 0, 0, DateTimeKind.Utc)),
            SearchOn(new DateTime(2026, 11, 8, 23, 30, 0, DateTimeKind.Utc)),
            SearchOn(new DateTime(2026, 11, 16, 0, 0, 0, DateTimeKind.Utc))
        ];

        var demand = DemandAnalysis.AnalyzeZone(CentralZone, wednesdayToTuesday, searches, []);

        demand.Weeks.Should().Equal(
            new WeeklyDemand(new Period(new DateOnly(2026, 11, 4), new DateOnly(2026, 11, 8)), 2),
            new WeeklyDemand(new Period(new DateOnly(2026, 11, 9), new DateOnly(2026, 11, 15)), 0),
            new WeeklyDemand(new Period(new DateOnly(2026, 11, 16), new DateOnly(2026, 11, 17)), 1));
    }

    [Fact]
    public void Covered_zone_without_searches_is_shown_without_an_average()
    {
        var tour = TourPublishedAt("Salaši", CenterOf(CentralZone), PublishedAt);

        var demand = DemandAnalysis.Analyze(AreaAroundCentralZone(), November, [], [tour]);

        demand.Zones.Should().Equal(new ZoneDemand(CentralZone, 0, null, new ZoneCoverage("Salaši", PublishedAt, 0, 0)));
    }

    [Fact]
    public void Zone_that_is_both_highlighted_and_covered_has_the_status_of_a_covered_one()
    {
        var searches = SearchesAt(CenterOf(CentralZone), 10, 0);
        var tour = TourPublishedAt("Salaši", CenterOf(CentralZone), PublishedAt);

        var demand = DemandAnalysis.Analyze(AreaAroundCentralZone(), November, searches, [tour]);

        var zone = demand.Zones.Should().ContainSingle().Subject;
        zone.IsHighlighted().Should().BeTrue();
        zone.Status().Should().Be(ZoneStatus.Covered);
    }

    [Fact]
    public void Zone_with_two_tours_is_covered_by_the_one_published_first()
    {
        var later = TourPublishedAt("Kasnija tura", CenterOf(CentralZone), PublishedAt.AddDays(1));
        var earlier = TourPublishedAt("Ranija tura", CenterOf(CentralZone), PublishedAt);

        var demand = DemandAnalysis.Analyze(AreaAroundCentralZone(), November, [], [later, earlier]);

        demand.Zones.Should().ContainSingle().Which.Coverage.Should().Be(new ZoneCoverage("Ranija tura", PublishedAt, 0, 0));
    }

    [Fact]
    public void Search_at_the_very_moment_of_publishing_counts_as_after_it()
    {
        List<LocationSearch> searches = [SearchOn(PublishedAt.AddSeconds(-1)), SearchOn(PublishedAt)];
        var tour = TourPublishedAt("Salaši", CenterOf(CentralZone), PublishedAt);

        var demand = DemandAnalysis.Analyze(AreaAroundCentralZone(), November, searches, [tour]);

        demand.Zones.Should().ContainSingle().Which.Coverage.Should().Be(new ZoneCoverage("Salaši", PublishedAt, 1, 1));
    }

    [Fact]
    public void Covered_zone_the_circle_does_not_touch_is_left_out()
    {
        var tour = TourPublishedAt("Salaši", CenterOf(NorthEasternZone), PublishedAt);

        var demand = DemandAnalysis.Analyze(AreaAroundCentralZone(), November, [], [tour]);

        demand.Zones.Should().BeEmpty();
    }

    [Fact]
    public void Details_of_a_covered_zone_have_the_tour_its_publishing_time_and_the_searches_before_and_after_it()
    {
        List<LocationSearch> searches =
        [
            SearchOn(PublishedAt.AddDays(-2)),
            SearchOn(PublishedAt.AddDays(-1)),
            SearchOn(PublishedAt.AddDays(1))
        ];
        var tour = TourPublishedAt("Salaši", CenterOf(CentralZone), PublishedAt);

        var demand = DemandAnalysis.AnalyzeZone(CentralZone, November, searches, [tour]);

        demand.Coverage.Should().Be(new ZoneCoverage("Salaši", PublishedAt, 2, 1));
    }

    // Reaches the four zones that share an edge with the central one, but neither their centers nor the
    // zones that touch only its corners.
    private static SearchArea AreaAroundCentralZone()
    {
        return new SearchArea(CenterOf(CentralZone), 0.6);
    }

    private static Location CenterOf(Zone zone)
    {
        var bounds = zone.Bounds();
        return new Location((bounds.MinLatitude + bounds.MaxLatitude) / 2, (bounds.MinLongitude + bounds.MaxLongitude) / 2);
    }

    private static List<LocationSearch> SearchesAt(Location center, int count, int resultCount)
    {
        return Enumerable.Range(0, count)
            .Select(_ => new LocationSearch(Guid.NewGuid(), new SearchArea(center, 2), SearchedAt, [], [], null, resultCount, false))
            .ToList();
    }

    private static LocationSearch SearchByTitleAt(Location center)
    {
        return new LocationSearch(Guid.NewGuid(), new SearchArea(center, 2), SearchedAt, [], ["grad"], null, 20, true);
    }

    private static LocationSearch SearchWithFilters(List<TourDifficulty> difficulties, List<string> tags, PriceRange? priceRange)
    {
        return new LocationSearch(
            Guid.NewGuid(), new SearchArea(CenterOf(CentralZone), 2), SearchedAt, difficulties, tags, priceRange, 1, false);
    }

    private static LocationSearch SearchOn(DateTime searchedAt)
    {
        return new LocationSearch(Guid.NewGuid(), new SearchArea(CenterOf(CentralZone), 2), searchedAt, [], [], null, 1, false);
    }

    private static Tour TourPublishedAt(string name, Location start, DateTime publishedAt)
    {
        var tour = new Tour(Guid.NewGuid(), name, new string('o', 100), TourDifficulty.Easy, ["salaš"], new GroupSize(1, 10));
        tour.AddTransportTime(TransportMode.Walking, 60);
        tour.AddKeyPoint("Početak", "Opis tačke.", Guid.NewGuid(), null, true, start);
        tour.AddKeyPoint("Kraj", "Opis tačke.", Guid.NewGuid(), null, false, start);
        tour.Publish(new Price(true, 0), publishedAt);
        return tour;
    }
}
