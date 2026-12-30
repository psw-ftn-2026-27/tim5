namespace Exploration.Domain.LocationSearches;

// The tour that filled the gap in one zone, with the searches of the period split at its publishing.
public sealed record ZoneCoverage(
    string TourName,
    DateTime PublishedAt,
    int SearchCountBefore,
    int SearchCountAfter);
