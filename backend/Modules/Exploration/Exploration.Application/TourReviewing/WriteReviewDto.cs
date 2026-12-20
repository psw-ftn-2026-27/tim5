namespace Exploration.Application.TourReviewing;

public sealed record WriteReviewDto(int Rating, string Comment, List<Guid>? ImageIds);
