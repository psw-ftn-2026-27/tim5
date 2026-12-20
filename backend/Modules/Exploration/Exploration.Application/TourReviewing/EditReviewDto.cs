namespace Exploration.Application.TourReviewing;

public sealed record EditReviewDto(int Rating, string Comment, List<Guid>? ImageIds);
