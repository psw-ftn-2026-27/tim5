namespace Exploration.Application.TourReviews;

public sealed record TourRatingDto(Guid TourId, Guid TouristId, int Rating);
