using Exploration.Application.TourExecutions;
using Exploration.Application.TourReviews;
using Exploration.Application.Tours;
using Exploration.Domain.TourReviews;
using Payment.Contracts;
using Shared.Domain.Exceptions;

namespace Exploration.Application.TourReviewing;

public sealed class TourReviewingQueries
{
    private readonly ITourReviewReadRepository _reviewReadRepository;
    private readonly ITourRepository _tourRepository;
    private readonly ITourExecutionRepository _executionRepository;
    private readonly IPaymentApi _paymentApi;

    public TourReviewingQueries(
        ITourReviewReadRepository reviewReadRepository,
        ITourRepository tourRepository,
        ITourExecutionRepository executionRepository,
        IPaymentApi paymentApi)
    {
        _reviewReadRepository = reviewReadRepository;
        _tourRepository = tourRepository;
        _executionRepository = executionRepository;
        _paymentApi = paymentApi;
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
}
