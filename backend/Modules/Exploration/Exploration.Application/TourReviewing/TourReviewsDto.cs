using Shared.Domain;

namespace Exploration.Application.TourReviewing;

public sealed record TourReviewsDto(
    TourReviewStatisticsDto Statistics,
    PageResult<PublicTourReviewDto> Reviews);
