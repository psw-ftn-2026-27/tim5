namespace Exploration.Application.DemandAnalytics;

public sealed record ZoneCoverageDto(
    string TourName,
    DateTime PublishedAt,
    int SearchCountBefore,
    int SearchCountAfter);
