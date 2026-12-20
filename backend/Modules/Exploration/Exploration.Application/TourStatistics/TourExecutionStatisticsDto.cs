namespace Exploration.Application.TourStatistics;

public sealed record TourExecutionStatisticsDto(
    Guid TourId,
    string TourName,
    int Started,
    int Completed,
    int Abandoned,
    int InProgress,
    double? AverageDurationInMinutes,
    List<PlaceStatisticsDto> Places);
