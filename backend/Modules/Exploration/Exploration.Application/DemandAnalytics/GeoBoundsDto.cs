namespace Exploration.Application.DemandAnalytics;

public sealed record GeoBoundsDto(
    double MinLatitude,
    double MaxLatitude,
    double MinLongitude,
    double MaxLongitude);
