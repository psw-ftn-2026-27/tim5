namespace Exploration.Application.TourStatistics;

public sealed record MonthlyRatingDto(
    int Year,
    int Month,
    double AverageRating);
