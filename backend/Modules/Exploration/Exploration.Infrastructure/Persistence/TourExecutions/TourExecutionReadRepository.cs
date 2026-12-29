using Exploration.Application.ExecutionHistory;
using Exploration.Application.TourExecution;
using Exploration.Application.TourExecutions;
using Exploration.Application.Tours;
using Exploration.Contracts;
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
    // Only completed key points carry their secret. An execution left without activity for longer than
    // the limit is not active, repeating TourExecution.IsAbandonedAt.
    public Task<ActiveTourExecutionDto?> GetActiveAsync(Guid touristId, DateTime now)
    {
        var inactiveBefore = now - TourExecution.InactivityLimit;

        return _dbContext.TourExecutions
            .Where(execution => execution.TouristId == touristId
                && execution.Status == TourExecutionStatus.Active
                && execution.LastActivity >= inactiveBefore)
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

    // The status, the duration and whether the execution can be continued repeat TourExecution.IsAbandonedAt,
    // TourExecution.Duration and TourExecution.ResumableUntil, plus the rule that only the tourist's last
    // execution of a tour can be continued, because a list is projected rather than loaded as aggregates.
    public async Task<PageResult<ExecutionHistoryItemDto>> GetHistoryAsync(Guid touristId, int page, int pageSize, DateTime now)
    {
        var inactiveBefore = now - TourExecution.InactivityLimit;
        var resumableSince = now - TourExecution.ResumeLimit;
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
                    execution.CompletionPercentage,
                    Pauses = execution.Pauses.Select(pause => new { pause.From, pause.To }).ToList(),
                    IsLastOfTour = !_dbContext.TourExecutions.Any(other =>
                        other.TouristId == execution.TouristId
                        && other.TourId == execution.TourId
                        && other.StartedAt > execution.StartedAt)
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
                TimeWithoutPauses(row.StartedAt, row.LastActivity, row.Pauses.Select(pause => new Pause(pause.From, pause.To)).ToList()).TotalMinutes,
                row.CompletionPercentage,
                row.Status == TourExecutionStatus.Abandoned && row.LastActivity >= resumableSince && row.IsLastOfTour))
            .ToList();
        return new PageResult<ExecutionHistoryItemDto>(items, totalCount);
    }

    private static TimeSpan TimeWithoutPauses(DateTime from, DateTime to, IReadOnlyList<Pause> pauses)
    {
        var time = to - from;
        foreach (var pause in pauses)
        {
            var pausedFrom = pause.From > from ? pause.From : from;
            var pausedTo = pause.To < to ? pause.To : to;
            if (pausedTo > pausedFrom)
            {
                time -= pausedTo - pausedFrom;
            }
        }
        return time;
    }

    // A review can be written only after starting the tour, so every rating belongs to a row of executions.
    public async Task<List<TourUsageDto>> GetUsageAsync(IReadOnlyCollection<Guid> tourIds)
    {
        var startedTours = await _dbContext.TourExecutions
            .Where(execution => tourIds.Contains(execution.TourId))
            .GroupBy(execution => new { execution.TourId, execution.TouristId })
            .Select(executions => new
            {
                executions.Key.TourId,
                executions.Key.TouristId,
                Completed = executions.Any(execution => execution.Status == TourExecutionStatus.Completed)
            })
            .ToListAsync();

        var ratings = await _dbContext.TourReviews
            .Where(review => tourIds.Contains(review.TourId))
            .Select(review => new { review.TourId, review.TouristId, review.Rating.Value })
            .ToDictionaryAsync(review => (review.TourId, review.TouristId), review => review.Value);

        return startedTours
            .Select(started => new TourUsageDto(
                started.TourId,
                started.TouristId,
                started.Completed,
                ratings.TryGetValue((started.TourId, started.TouristId), out var rating) ? rating : null))
            .ToList();
    }
}
