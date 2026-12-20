using Exploration.Application.TourExecutions;
using Exploration.Application.TourReviews;
using Exploration.Application.Tours;
using Exploration.Domain.TourReviews;
using Identity.Contracts;
using Payment.Contracts;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Exploration.Application.TourReviewing;

public sealed class TourReviewingQueries
{
    private readonly ITourReviewReadRepository _reviewReadRepository;
    private readonly ITourRepository _tourRepository;
    private readonly ITourExecutionRepository _executionRepository;
    private readonly IPaymentApi _paymentApi;
    private readonly ITourReadRepository _tourReadRepository;
    private readonly IIdentityApi _identityApi;

    public TourReviewingQueries(
        ITourReviewReadRepository reviewReadRepository,
        ITourRepository tourRepository,
        ITourExecutionRepository executionRepository,
        IPaymentApi paymentApi,
        ITourReadRepository tourReadRepository,
        IIdentityApi identityApi)
    {
        _reviewReadRepository = reviewReadRepository;
        _tourRepository = tourRepository;
        _executionRepository = executionRepository;
        _paymentApi = paymentApi;
        _tourReadRepository = tourReadRepository;
        _identityApi = identityApi;
    }

    // The refusal reason is stored nowhere: TourReviewer derives it from the tour, the purchase and the executions.
    public async Task<MyTourReviewDto> GetMyReviewAsync(Guid tourId, Guid touristId)
    {
        var tour = await _tourRepository.GetByIdAsync(tourId);
        if (tour is null)
        {
            throw new NotFoundException($"Tour {tourId} does not exist.");
        }

        var isPurchased = await _paymentApi.HasPurchasedAsync(touristId, tourId);
        var executions = await _executionRepository.GetByTouristAndTourAsync(touristId, tourId);
        var review = await _reviewReadRepository.GetByTourAndTouristAsync(tourId, touristId);

        var refusalReason = TourReviewer.RefusalReason(tour, isPurchased, executions, DateTime.UtcNow);
        return new MyTourReviewDto(review, refusalReason);
    }

    // Reviews are shown only for a published tour; an archived tour's reviews stay stored and show again once it is reactivated.
    public async Task<TourReviewsDto> GetTourReviewsAsync(Guid tourId, TourReviewSortOrder sort, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var publishedIds = await _tourReadRepository.GetPublishedIdsAsync([tourId]);
        if (!publishedIds.Contains(tourId))
        {
            throw new NotFoundException($"Tour {tourId} does not exist.");
        }

        var statistics = await _reviewReadRepository.GetStatisticsAsync(tourId);
        var reviews = await _reviewReadRepository.GetPageAsync(tourId, sort, page, pageSize);

        var touristIds = reviews.Items.Select(review => review.TouristId).Distinct().ToList();
        var users = await _identityApi.GetByIdsAsync(touristIds);
        var usernamesById = users.ToDictionary(user => user.UserId, user => user.Username);

        var items = reviews.Items
            .Select(review => review with { TouristUsername = usernamesById.GetValueOrDefault(review.TouristId) })
            .ToList();
        return new TourReviewsDto(statistics, new PageResult<PublicTourReviewDto>(items, reviews.TotalCount));
    }
}
