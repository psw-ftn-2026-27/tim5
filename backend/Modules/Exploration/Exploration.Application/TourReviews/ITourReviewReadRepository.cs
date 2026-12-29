using Exploration.Application.TourReviewing;
using Exploration.Application.TourStatistics;
using Shared.Domain;

namespace Exploration.Application.TourReviews;

public interface ITourReviewReadRepository
{
    Task<TourReviewDto?> GetByTourAndTouristAsync(Guid tourId, Guid touristId);

    Task<TourReviewStatisticsDto> GetStatisticsAsync(Guid tourId);

    Task<PageResult<PublicTourReviewDto>> GetPageAsync(Guid tourId, TourReviewSortOrder sort, int page, int pageSize);

    Task<List<MonthlyRatingDto>> GetMonthlyAveragesAsync(Guid tourId);

    Task<List<TourRatingDto>> GetRatingsAsync(IReadOnlyCollection<Guid> tourIds);
}
