using Exploration.Domain.Tours;

namespace Exploration.Domain.LocationSearches;

public static class DemandAnalysis
{
    private const int TopValueCount = 3;

    // The searches and the tours must cover whole zones, also outside the circle: the totals count only
    // searches inside it, while a shown zone that overlaps it has the numbers of the whole zone.
    public static DemandSummary Analyze(
        SearchArea area,
        Period period,
        IReadOnlyCollection<LocationSearch> searches,
        IReadOnlyCollection<Tour> tours)
    {
        var counted = CountedIn(period, searches);
        var inArea = counted.Where(search => area.Contains(search.Area.Center)).ToList();

        return new DemandSummary(
            inArea.Count,
            inArea.Count == 0 ? null : inArea.Average(search => search.ResultCount),
            TopDifficulties(inArea),
            TopTags(inArea),
            TopPriceRanges(inArea),
            ShownZones(area, counted, CoveringIn(period, tours)));
    }

    public static ZoneDemandSummary AnalyzeZone(
        Zone zone,
        Period period,
        IReadOnlyCollection<LocationSearch> searches,
        IReadOnlyCollection<Tour> tours)
    {
        var inZone = CountedInZone(zone, period, searches);
        var coveringTours = CoveringIn(period, tours).Where(tour => tour.StartZone() == zone);

        return new ZoneDemandSummary(
            inZone.Count,
            TopTags(inZone),
            TopDifficulties(inZone),
            period.Weeks()
                .Select(week => new WeeklyDemand(week, inZone.Count(search => week.Contains(search.SearchedAt))))
                .ToList(),
            CoverageBy(coveringTours, inZone));
    }

    // Depends only on the searches, so a highlighted zone that a tour covers is still highlighted.
    public static bool IsZoneHighlighted(Zone zone, Period period, IReadOnlyCollection<LocationSearch> searches)
    {
        return DemandIn(zone, CountedInZone(zone, period, searches), []).IsHighlighted();
    }

    private static List<LocationSearch> CountedInZone(Zone zone, Period period, IReadOnlyCollection<LocationSearch> searches)
    {
        return CountedIn(period, searches)
            .Where(search => Zone.Containing(search.Area.Center) == zone)
            .ToList();
    }

    private static List<LocationSearch> CountedIn(Period period, IReadOnlyCollection<LocationSearch> searches)
    {
        return searches
            .Where(search => !search.IsSearchForSpecificTour())
            .Where(search => period.Contains(search.SearchedAt))
            .ToList();
    }

    private static List<Tour> CoveringIn(Period period, IReadOnlyCollection<Tour> tours)
    {
        return tours.Where(tour => tour.CoversDemandIn(period)).ToList();
    }

    // The zones come from the tours too, so a covered zone without searches is not lost. Highlighted zones
    // come before covered ones, and in each group those with the most searches come first.
    private static List<ZoneDemand> ShownZones(SearchArea area, List<LocationSearch> searches, List<Tour> coveringTours)
    {
        var searchesByZone = searches.ToLookup(search => Zone.Containing(search.Area.Center));
        var toursByZone = coveringTours.ToLookup(tour => tour.StartZone());

        return searchesByZone.Select(group => group.Key)
            .Union(toursByZone.Select(group => group.Key).OfType<Zone>())
            .Where(zone => area.Overlaps(zone))
            .Select(zone => DemandIn(zone, searchesByZone[zone].ToList(), toursByZone[zone]))
            .Where(demand => demand.Status() is not null)
            .OrderBy(demand => demand.Status() == ZoneStatus.Covered)
            .ThenByDescending(demand => demand.SearchCount)
            .ThenBy(demand => demand.Zone.Row)
            .ThenBy(demand => demand.Zone.Column)
            .ToList();
    }

    private static ZoneDemand DemandIn(Zone zone, List<LocationSearch> inZone, IEnumerable<Tour> coveringTours)
    {
        return new ZoneDemand(
            zone,
            inZone.Count,
            inZone.Count == 0 ? null : inZone.Average(search => search.ResultCount),
            CoverageBy(coveringTours, inZone));
    }

    // The tour published first filled the gap; a search at the very moment of its publishing counts as after.
    private static ZoneCoverage? CoverageBy(IEnumerable<Tour> coveringTours, List<LocationSearch> inZone)
    {
        var firstTour = coveringTours.MinBy(tour => tour.PublishedAt);
        if (firstTour is null)
        {
            return null;
        }

        var publishedAt = firstTour.PublishedAt!.Value;
        var countBefore = inZone.Count(search => search.SearchedAt < publishedAt);
        return new ZoneCoverage(firstTour.Name, publishedAt, countBefore, inZone.Count - countBefore);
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
