using Exploration.Domain.Tours;

namespace Exploration.Domain.LocationSearches;

public static class LocationSearchRecorder
{
    // The new search, or null when it is the same as the explorer's last recorded search.
    public static LocationSearch? Record(
        LocationSearch? lastSearch,
        Guid explorerId,
        SearchArea? area,
        DateTime searchedAt,
        List<TourDifficulty> difficulties,
        List<string> tags,
        PriceRange? priceRange,
        int resultCount,
        bool usedTitle)
    {
        var search = new LocationSearch(explorerId, area, searchedAt, difficulties, tags, priceRange, resultCount, usedTitle);
        if (lastSearch is not null && search.IsSameAs(lastSearch))
        {
            return null;
        }

        return search;
    }
}
