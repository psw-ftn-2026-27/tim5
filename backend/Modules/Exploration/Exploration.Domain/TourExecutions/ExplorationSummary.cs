namespace Exploration.Domain.TourExecutions;

// Calculated by ExplorationStatistics; the distance is in meters, like DistanceCovered on an execution.
public sealed record ExplorationSummary(
    int Completed,
    int Abandoned,
    double CompletionPercentage,
    double DistanceCovered,
    TimeSpan? AverageDuration,
    List<string> FavouriteTags);
