using Exploration.Domain.Tours;

namespace Exploration.Application.DemandAnalytics;

// Without a tour that covers the zone there is no coverage.
public sealed record ZoneDemandDto(
    GeoBoundsDto Bounds,
    int SearchCount,
    List<string> TopTags,
    List<TourDifficulty> TopDifficulties,
    List<WeeklyDemandDto> Weeks,
    ZoneCoverageDto? Coverage);
