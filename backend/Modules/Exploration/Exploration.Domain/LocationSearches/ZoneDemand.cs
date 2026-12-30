namespace Exploration.Domain.LocationSearches;

// How much explorers searched in one zone and how many tours they found on average.
public sealed record ZoneDemand(Zone Zone, int SearchCount, double AverageResultCount)
{
    private const int MinHighlightedSearchCount = 10;
    private const double HighlightedAverageResultLimit = 3;

    public bool IsHighlighted()
    {
        return SearchCount >= MinHighlightedSearchCount && AverageResultCount < HighlightedAverageResultLimit;
    }
}
