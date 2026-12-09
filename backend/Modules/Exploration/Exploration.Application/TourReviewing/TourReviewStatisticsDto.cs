namespace Exploration.Application.TourReviewing;

// Covers every review of the tour, whatever page and order are shown. A tour without reviews has no average.
public sealed record TourReviewStatisticsDto(
    double? AverageRating,
    int TotalCount,
    List<RatingCountDto> RatingCounts);
