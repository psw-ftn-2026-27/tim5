using Exploration.Application.TourExecutions;
using Exploration.Application.Tours;
using Exploration.Domain.TourExecutions;
using Payment.Contracts;
using Shared.Domain.Exceptions;

namespace Exploration.Application.TourExecution;

public sealed class TourExecutionQueries
{
    private readonly ITourExecutionReadRepository _executionReadRepository;
    private readonly ITourExecutionRepository _executionRepository;
    private readonly ITourRepository _tourRepository;
    private readonly IPaymentApi _paymentApi;

    public TourExecutionQueries(
        ITourExecutionReadRepository executionReadRepository,
        ITourExecutionRepository executionRepository,
        ITourRepository tourRepository,
        IPaymentApi paymentApi)
    {
        _executionReadRepository = executionReadRepository;
        _executionRepository = executionRepository;
        _tourRepository = tourRepository;
        _paymentApi = paymentApi;
    }

    // An execution left without activity for longer than the limit is not shown as active.
    public async Task<ActiveTourExecutionDto> GetActiveAsync(Guid touristId)
    {
        var execution = await _executionReadRepository.GetActiveAsync(touristId, DateTime.UtcNow);
        if (execution is null)
        {
            throw new NotFoundException("You have no active tour.");
        }

        return execution;
    }

    // Null when the tourist cannot continue an execution of this tour now.
    public async Task<ResumeOfferDto?> GetResumeOfferAsync(Guid touristId, Guid tourId)
    {
        var tour = await _tourRepository.GetByIdAsync(tourId);
        if (tour is null)
        {
            throw new NotFoundException($"Tour {tourId} does not exist.");
        }

        var isPurchased = await _paymentApi.HasPurchasedAsync(touristId, tourId);
        var executions = await _executionRepository.GetByTouristAndTourAsync(touristId, tourId);
        var activeExecution = await _executionRepository.GetActiveByTouristAsync(touristId);
        if (!TourExecutionStarter.CanResume(tour, isPurchased, executions, activeExecution, DateTime.UtcNow))
        {
            return null;
        }

        var lastExecution = TourExecutionStarter.LastExecution(executions)!;
        return new ResumeOfferDto(lastExecution.CompletedKeyPoints.Count, tour.KeyPoints.Count, lastExecution.ResumableUntil());
    }
}
