using Exploration.Domain.Tours;

namespace Exploration.Domain.TourExecutions;

// A null key point is the place before the first key point.
public sealed record PlaceStatistics(
    KeyPoint? KeyPoint,
    int Reached,
    double ReachedPercentage,
    TimeSpan? AverageTimeFromPrevious,
    int Abandonments,
    bool IsHighlighted);
