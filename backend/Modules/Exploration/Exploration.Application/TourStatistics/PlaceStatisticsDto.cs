using Exploration.Application.Tours;

namespace Exploration.Application.TourStatistics;

// The place before the first key point has no key point, so its key point fields are null.
public sealed record PlaceStatisticsDto(
    Guid? KeyPointId,
    string? Name,
    int? Order,
    LocationDto? Location,
    int Reached,
    double ReachedPercentage,
    double? AverageMinutesFromPrevious,
    int Abandonments,
    bool IsHighlighted);
