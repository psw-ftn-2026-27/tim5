namespace Exploration.Domain.TourExecutions;

// Calculated by TourExecutionStatistics; the places start with the one before the first key point, then follow the key points in order.
public sealed record TourExecutionSummary(
    int Started,
    int Completed,
    int Abandoned,
    int InProgress,
    TimeSpan? AverageDuration,
    List<PlaceStatistics> Places);
