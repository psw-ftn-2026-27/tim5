using Exploration.Application.ExecutionHistory;
using Exploration.Application.TourExecution;
using Exploration.Application.TourExecutions;
using Exploration.Application.Tours;
using Exploration.Domain.TourExecutions;
using Microsoft.EntityFrameworkCore;
using Shared.Domain;

namespace Exploration.Infrastructure.Persistence.TourExecutions;

internal sealed class TourExecutionReadRepository : ITourExecutionReadRepository
{
    private readonly ExplorationDbContext _dbContext;

    public TourExecutionReadRepository(ExplorationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // The next key point is the uncompleted one with the lowest order, the same rule as Tour.NextKeyPoint().
    // Only completed key points carry their secret.
    public Task<ActiveTourExecutionDto?> GetActiveAsync(Guid touristId)
    {
        return _dbContext.TourExecutions
            .Where(execution => execution.TouristId == touristId && execution.Status == TourExecutionStatus.Active)
            .Join(
                _dbContext.Tours,
                execution => execution.TourId,
                tour => tour.Id,
                (execution, tour) => new { Execution = execution, Tour = tour })
            .Join(
                _dbContext.TouristPositions,
                executionTour => executionTour.Execution.TouristId,
                position => position.UserId,
                (executionTour, position) => new ActiveTourExecutionDto(
                    executionTour.Tour.Id,
                    executionTour.Tour.Name,
                    new LocationDto(position.Location.Latitude, position.Location.Longitude),
                    executionTour.Tour.KeyPoints
                        .Where(keyPoint => !executionTour.Execution.CompletedKeyPoints.Any(completed => completed.KeyPointId == keyPoint.Id))
                        .OrderBy(keyPoint => keyPoint.Order)
                        .Select(keyPoint => new NextKeyPointDto(
                            keyPoint.Name,
                            new LocationDto(keyPoint.Location.Latitude, keyPoint.Location.Longitude)))
                        .First(),
                    executionTour.Execution.CompletedKeyPoints
                        .OrderBy(completed => completed.ReachedAt)
                        .Select(completed => new CompletedKeyPointDto(
                            completed.KeyPointId,
                            executionTour.Tour.KeyPoints.First(keyPoint => keyPoint.Id == completed.KeyPointId).Name,
                            completed.ReachedAt,
                            executionTour.Tour.KeyPoints.First(keyPoint => keyPoint.Id == completed.KeyPointId).Secret))
                        .ToList()))
            .FirstOrDefaultAsync();
    }

    // The status and the duration repeat TourExecution.IsAbandonedAt and TourExecution.Duration,
    // because a list is projected rather than loaded as aggregates.
    public async Task<PageResult<ExecutionHistoryItemDto>> GetHistoryAsync(Guid touristId, int page, int pageSize, DateTime now)
    {
        var inactiveBefore = now - TourExecution.InactivityLimit;
        var executions = _dbContext.TourExecutions.Where(execution => execution.TouristId == touristId);

        var totalCount = await executions.CountAsync();
        var rows = await executions
            .Join(
                _dbContext.Tours,
                execution => execution.TourId,
                tour => tour.Id,
                (execution, tour) => new
                {
                    execution.Id,
                    execution.TourId,
                    TourName = tour.Name,
                    Status = execution.Status == TourExecutionStatus.Active && execution.LastActivity < inactiveBefore
                        ? TourExecutionStatus.Abandoned
                        : execution.Status,
                    execution.StartedAt,
                    execution.LastActivity,
                    execution.CompletionPercentage
                })
            .OrderByDescending(row => row.StartedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var items = rows
            .Select(row => new ExecutionHistoryItemDto(
                row.Id,
                row.TourId,
                row.TourName,
                row.Status,
                row.StartedAt,
                (row.LastActivity - row.StartedAt).TotalMinutes,
                row.CompletionPercentage))
            .ToList();
        return new PageResult<ExecutionHistoryItemDto>(items, totalCount);
    }
}
