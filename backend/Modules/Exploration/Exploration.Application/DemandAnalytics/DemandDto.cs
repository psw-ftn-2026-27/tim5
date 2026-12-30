using Exploration.Domain.Tours;

namespace Exploration.Application.DemandAnalytics;

// Without searches in the area there is no average.
public sealed record DemandDto(
    int SearchCount,
    double? AverageResultCount,
    List<TourDifficulty> TopDifficulties,
    List<string> TopTags,
    List<PriceRangeDto> TopPriceRanges,
    List<HighlightedZoneDto> HighlightedZones);
