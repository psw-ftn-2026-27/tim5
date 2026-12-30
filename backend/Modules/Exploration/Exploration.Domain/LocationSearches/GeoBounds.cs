namespace Exploration.Domain.LocationSearches;

// A rectangle on the map, in degrees.
public sealed record GeoBounds(
    double MinLatitude,
    double MaxLatitude,
    double MinLongitude,
    double MaxLongitude);
