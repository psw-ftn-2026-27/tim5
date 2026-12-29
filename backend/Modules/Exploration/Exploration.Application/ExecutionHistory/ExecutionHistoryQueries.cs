using Exploration.Application.TourExecutions;
using Exploration.Application.Tours;
using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Exploration.Application.ExecutionHistory;

public sealed class ExecutionHistoryQueries
{
    private readonly ITourExecutionReadRepository _executionReadRepository;
    private readonly ITourExecutionRepository _executionRepository;
    private readonly ITourRepository _tourRepository;

    public ExecutionHistoryQueries(
        ITourExecutionReadRepository executionReadRepository,
        ITourExecutionRepository executionRepository,
        ITourRepository tourRepository)
    {
        _executionReadRepository = executionReadRepository;
        _executionRepository = executionRepository;
        _tourRepository = tourRepository;
    }

    public Task<PageResult<ExecutionHistoryItemDto>> GetHistoryAsync(Guid touristId, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        return _executionReadRepository.GetHistoryAsync(touristId, page, pageSize, DateTime.UtcNow);
    }

    // Another tourist's execution does not exist for the caller. A missed key point never carries its secret.
    // It can be continued when it is abandoned, within the resume limit, and the tourist's last one on its tour;
    // whether the tourist may continue it right now is answered by the resume offer on the tour preview.
    public async Task<ExecutionDetailsDto> GetExecutionAsync(Guid touristId, Guid executionId)
    {
        var execution = await _executionRepository.GetByIdAsync(executionId);
        if (execution is null || execution.TouristId != touristId)
        {
            throw new NotFoundException($"Tour execution {executionId} does not exist.");
        }

        var tour = await _tourRepository.GetByIdAsync(execution.TourId);
        if (tour is null)
        {
            throw new NotFoundException($"Tour {execution.TourId} does not exist.");
        }

        var executionsOfTour = await _executionRepository.GetByTouristAndTourAsync(touristId, execution.TourId);

        var now = DateTime.UtcNow;
        var status = execution.IsAbandonedAt(now) ? TourExecutionStatus.Abandoned : execution.Status;
        var isLastOfTour = TourExecutionStarter.LastExecution(executionsOfTour)?.Id == execution.Id;
        var canBeContinued = execution.IsAbandonedAt(now) && now <= execution.ResumableUntil() && isLastOfTour;
        var keyPoints = tour.KeyPoints.OrderBy(keyPoint => keyPoint.Order).ToList();
        var plannedPath = execution.RevealsPlannedPath(now)
            ? keyPoints.Select(keyPoint => ToDto(keyPoint.Location)).ToList()
            : [];
        var missedKeyPoints = TourProgress.MissedKeyPoints(execution, tour, now)
            .Select(keyPoint => new MissedKeyPointDto(keyPoint.Id, keyPoint.Name, ToDto(keyPoint.Location)))
            .ToList();

        return new ExecutionDetailsDto(
            execution.Id,
            tour.Id,
            tour.Name,
            status,
            execution.StartedAt,
            execution.Duration().TotalMinutes,
            execution.CompletionPercentage,
            canBeContinued,
            execution.PathParts()
                .Select(part => part.Select(recorded => ToDto(recorded.Location)).ToList())
                .ToList(),
            execution.DistanceCovered(),
            execution.CompletedKeyPoints.Select(completed => ToReachedDto(completed, keyPoints)).ToList(),
            plannedPath,
            missedKeyPoints);
    }

    // Only the tours of the completed executions are loaded, because only their tags are needed.
    public async Task<ExplorationStatisticsDto> GetExplorationStatisticsAsync(Guid touristId)
    {
        var executions = await _executionRepository.GetByTouristAsync(touristId);
        var completedTourIds = executions
            .Where(execution => execution.Status == TourExecutionStatus.Completed)
            .Select(execution => execution.TourId)
            .Distinct()
            .ToList();
        var tours = await _tourRepository.GetByIdsAsync(completedTourIds);

        var summary = ExplorationStatistics.Calculate(executions, tours, DateTime.UtcNow);

        return new ExplorationStatisticsDto(
            summary.Completed,
            summary.Abandoned,
            summary.CompletionPercentage,
            summary.DistanceCovered / 1000,
            summary.AverageDuration?.TotalMinutes,
            summary.FavouriteTags);
    }

    private static ReachedKeyPointDto ToReachedDto(CompletedKeyPoint completed, List<KeyPoint> keyPoints)
    {
        var keyPoint = keyPoints.Single(keyPoint => keyPoint.Id == completed.KeyPointId);
        return new ReachedKeyPointDto(keyPoint.Id, keyPoint.Name, ToDto(keyPoint.Location), completed.ReachedAt);
    }

    private static LocationDto ToDto(Location location)
    {
        return new LocationDto(location.Latitude, location.Longitude);
    }
}
