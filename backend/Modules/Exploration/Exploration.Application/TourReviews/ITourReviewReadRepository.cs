using Exploration.Application.TourReviewing;
using Shared.Domain;

namespace Exploration.Application.TourReviews;

public interface ITourReviewReadRepository
{
    Task<TourReviewDto?> GetByTourAndTouristAsync(Guid tourId, Guid touristId);

    Task<TourReviewStatisticsDto> GetStatisticsAsync(Guid tourId);

    Task<PageResult<PublicTourReviewDto>> GetPageAsync(Guid tourId, TourReviewSortOrder sort, int page, int pageSize);
}
