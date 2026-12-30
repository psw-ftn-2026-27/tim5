using Exploration.Domain.LocationSearches;

namespace Exploration.Application.DemandAnalytics;

// Without searches in the zone there is no average; only a covered zone has the last three values.
public sealed record DemandZoneDto(
    ZoneStatus Status,
    int Row,
    int Column,
    GeoBoundsDto Bounds,
    int SearchCount,
    double? AverageResultCount,
    DateTime? PublishedAt,
    int? SearchCountBefore,
    int? SearchCountAfter);
