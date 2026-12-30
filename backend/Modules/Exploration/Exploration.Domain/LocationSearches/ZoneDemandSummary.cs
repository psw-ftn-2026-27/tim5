using Exploration.Domain.Tours;

namespace Exploration.Domain.LocationSearches;

// Calculated by DemandAnalysis for one zone; the weeks follow each other from the oldest, and a zone
// that no tour covers has no coverage.
public sealed record ZoneDemandSummary(
    int SearchCount,
    List<string> TopTags,
    List<TourDifficulty> TopDifficulties,
    List<WeeklyDemand> Weeks,
    ZoneCoverage? Coverage);
