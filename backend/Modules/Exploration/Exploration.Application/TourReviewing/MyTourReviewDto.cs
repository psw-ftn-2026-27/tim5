namespace Exploration.Application.TourReviewing;

// The tourist's own review of a tour, if any, and why they may not write or edit one, if they may not.
public sealed record MyTourReviewDto(TourReviewDto? Review, string? RefusalReason);
