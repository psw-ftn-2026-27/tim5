using Exploration.Domain.Tours;

namespace Exploration.Domain.LocationSearches;

// Calculated by DemandAnalysis for a search area; without searches there is no average.
public sealed record DemandSummary(
    int SearchCount,
    double? AverageResultCount,
    List<TourDifficulty> TopDifficulties,
    List<string> TopTags,
    List<PriceRange> TopPriceRanges,
    List<ZoneDemand> HighlightedZones);
