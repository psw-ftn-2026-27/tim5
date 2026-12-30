namespace Exploration.Application.DemandAnalytics;

public sealed record HighlightedZoneDto(
    int Row,
    int Column,
    GeoBoundsDto Bounds,
    int SearchCount,
    double AverageResultCount);
