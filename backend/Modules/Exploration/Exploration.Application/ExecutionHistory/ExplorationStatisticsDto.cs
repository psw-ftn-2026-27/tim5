namespace Exploration.Application.ExecutionHistory;

public sealed record ExplorationStatisticsDto(
    int Completed,
    int Abandoned,
    double CompletionPercentage,
    double DistanceCoveredInKilometers,
    double? AverageDurationInMinutes,
    List<string> FavouriteTags);
