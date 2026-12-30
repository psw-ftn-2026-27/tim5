using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;
using FluentAssertions;
using Xunit;

namespace Exploration.Tests.Unit.LocationSearches;

public class LocationSearchRecorderTests
{
    private static readonly Guid ExplorerId = Guid.NewGuid();
    private static readonly DateTime LastSearchedAt = new(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Search_is_recorded_when_the_explorer_has_no_earlier_search()
    {
        var search = Record(null, 45.2551, 19.8451, 2, TourDifficulty.Easy, "grad", 500, false);

        search.Should().NotBeNull();
        search!.ExplorerId.Should().Be(ExplorerId);
        search.Area.Should().Be(new SearchArea(new Location(45.2551, 19.8451), 2));
        search.ResultCount.Should().Be(3);
    }

    [Fact]
    public void Search_the_same_as_the_explorers_last_one_is_not_recorded()
    {
        var search = Record(LastSearch(), 45.2551, 19.8451, 2, TourDifficulty.Easy, "grad", 500, false);

        search.Should().BeNull();
    }

    [Theory]
    [InlineData(45.2600, 19.8451, 2, TourDifficulty.Easy, "grad", 500, false)]
    [InlineData(45.2551, 19.8500, 2, TourDifficulty.Easy, "grad", 500, false)]
    [InlineData(45.2551, 19.8451, 3, TourDifficulty.Easy, "grad", 500, false)]
    [InlineData(45.2551, 19.8451, 2, TourDifficulty.Hard, "grad", 500, false)]
    [InlineData(45.2551, 19.8451, 2, TourDifficulty.Easy, "priroda", 500, false)]
    [InlineData(45.2551, 19.8451, 2, TourDifficulty.Easy, "grad", 300, false)]
    [InlineData(45.2551, 19.8451, 2, TourDifficulty.Easy, "grad", 500, true)]
    public void Search_differing_from_the_explorers_last_one_in_point_radius_difficulties_tags_price_or_title_is_recorded(
        double latitude, double longitude, double radiusInKm, TourDifficulty difficulty, string tag, int maxPrice, bool usedTitle)
    {
        var search = Record(LastSearch(), latitude, longitude, radiusInKm, difficulty, tag, maxPrice, usedTitle);

        search.Should().NotBeNull();
    }

    private static LocationSearch LastSearch()
    {
        return new LocationSearch(
            ExplorerId, new SearchArea(new Location(45.2551, 19.8451), 2), LastSearchedAt,
            [TourDifficulty.Easy], ["grad"], new PriceRange(100, 500), 1, false);
    }

    private static LocationSearch? Record(
        LocationSearch? lastSearch, double latitude, double longitude, double radiusInKm,
        TourDifficulty difficulty, string tag, int maxPrice, bool usedTitle)
    {
        return LocationSearchRecorder.Record(
            lastSearch, ExplorerId, new SearchArea(new Location(latitude, longitude), radiusInKm), LastSearchedAt.AddMinutes(5),
            [difficulty], [tag], new PriceRange(100, maxPrice), 3, usedTitle);
    }
}
