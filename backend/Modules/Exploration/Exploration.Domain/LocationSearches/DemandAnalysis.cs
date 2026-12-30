using Exploration.Domain.Tours;

namespace Exploration.Domain.LocationSearches;

public static class DemandAnalysis
{
    private const int TopValueCount = 3;

    // The searches must cover whole zones, also outside the circle: the totals count only searches inside
    // it, while a highlighted zone that overlaps it has the numbers of the whole zone.
    public static DemandSummary Analyze(SearchArea area, Period period, IReadOnlyCollection<LocationSearch> searches)
    {
        var counted = CountedIn(period, searches);
        var inArea = counted.Where(search => area.Contains(search.Area.Center)).ToList();

        return new DemandSummary(
            inArea.Count,
            inArea.Count == 0 ? null : inArea.Average(search => search.ResultCount),
            TopDifficulties(inArea),
            TopTags(inArea),
            TopPriceRanges(inArea),
            HighlightedZones(area, counted));
    }

    public static ZoneDemandSummary AnalyzeZone(Zone zone, Period period, IReadOnlyCollection<LocationSearch> searches)
    {
        var inZone = CountedIn(period, searches)
            .Where(search => Zone.Containing(search.Area.Center) == zone)
            .ToList();

        return new ZoneDemandSummary(
            inZone.Count,
            TopTags(inZone),
            TopDifficulties(inZone),
            period.Weeks()
                .Select(week => new WeeklyDemand(week, inZone.Count(search => week.Contains(search.SearchedAt))))
                .ToList());
    }

    private static List<LocationSearch> CountedIn(Period period, IReadOnlyCollection<LocationSearch> searches)
    {
        return searches
            .Where(search => !search.IsSearchForSpecificTour())
            .Where(search => period.Contains(search.SearchedAt))
            .ToList();
    }

    // The zones with the most searches come first.
    private static List<ZoneDemand> HighlightedZones(SearchArea area, List<LocationSearch> searches)
    {
        return searches
            .GroupBy(search => Zone.Containing(search.Area.Center))
            .Select(group => new ZoneDemand(group.Key, group.Count(), group.Average(search => search.ResultCount)))
            .Where(demand => demand.IsHighlighted() && area.Overlaps(demand.Zone))
            .OrderByDescending(demand => demand.SearchCount)
            .ThenBy(demand => demand.Zone.Row)
            .ThenBy(demand => demand.Zone.Column)
            .ToList();
    }

    // A search counts once for each value it used, even if the value was given twice.
    private static List<TourDifficulty> TopDifficulties(List<LocationSearch> searches)
    {
        return searches
            .SelectMany(search => search.Difficulties.Distinct())
            .GroupBy(difficulty => difficulty)
            .OrderByDescending(group => group.Count())
            .ThenBy(group => group.Key.ToString(), StringComparer.Ordinal)
            .Take(TopValueCount)
            .Select(group => group.Key)
            .ToList();
    }

    private static List<string> TopTags(List<LocationSearch> searches)
    {
        return searches
            .SelectMany(search => search.Tags.Distinct())
            .GroupBy(tag => tag)
            .OrderByDescending(group => group.Count())
            .ThenBy(group => group.Key, StringComparer.Ordinal)
            .Take(TopValueCount)
            .Select(group => group.Key)
            .ToList();
    }

    // Price ranges have no alphabetical order, so the lower one wins a tie; an open end is the widest.
    private static List<PriceRange> TopPriceRanges(List<LocationSearch> searches)
    {
        return searches
            .Where(search => search.PriceRange is not null)
            .GroupBy(search => search.PriceRange!)
            .OrderByDescending(group => group.Count())
            .ThenBy(group => group.Key.Min ?? int.MinValue)
            .ThenBy(group => group.Key.Max ?? int.MaxValue)
            .Take(TopValueCount)
            .Select(group => group.Key)
            .ToList();
    }
}
