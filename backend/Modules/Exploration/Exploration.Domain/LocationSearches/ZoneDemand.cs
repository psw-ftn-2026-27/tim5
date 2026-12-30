namespace Exploration.Domain.LocationSearches;

// How much explorers searched in one zone and how many tours they found on average; without searches
// there is no average, and without a tour that covers the zone there is no coverage.
public sealed record ZoneDemand(Zone Zone, int SearchCount, double? AverageResultCount, ZoneCoverage? Coverage)
{
    private const int MinHighlightedSearchCount = 10;
    private const double HighlightedAverageResultLimit = 3;

    public bool IsHighlighted()
    {
        return SearchCount >= MinHighlightedSearchCount && AverageResultCount < HighlightedAverageResultLimit;
    }

    // A covered zone is shown as covered whether or not it is highlighted; a zone that is neither has no status.
    public ZoneStatus? Status()
    {
        if (Coverage is not null)
        {
            return ZoneStatus.Covered;
        }

        return IsHighlighted() ? ZoneStatus.Highlighted : null;
    }
}
