using Exploration.Domain.Tours;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.TourExecutions;

public static class TourExecutionStatistics
{
    // The current time is passed in, because whether an active execution counts as abandoned depends on it.
    public static TourExecutionSummary Calculate(Tour tour, IReadOnlyCollection<TourExecution> executions, DateTime now)
    {
        if (tour.Status == TourStatus.Draft)
        {
            throw new DomainException("A draft tour has no statistics.");
        }

        var started = executions.Count;
        var completed = executions.Where(execution => execution.Status == TourExecutionStatus.Completed).ToList();
        var abandoned = executions.Where(execution => execution.IsAbandonedAt(now)).ToList();
        var inProgress = started - completed.Count - abandoned.Count;

        var places = new List<PlaceStatistics>
        {
            CalculateStartPlace(started, abandoned)
        };
        foreach (var keyPoint in tour.KeyPoints.OrderBy(keyPoint => keyPoint.Order))
        {
            places.Add(CalculateKeyPointPlace(keyPoint, executions, started, abandoned));
        }

        return new TourExecutionSummary(
            started,
            completed.Count,
            abandoned.Count,
            inProgress,
            AverageOrNull(completed.Select(execution => execution.Duration()).ToList()),
            Highlight(places));
    }

    // Every started execution was at the place before the first key point.
    private static PlaceStatistics CalculateStartPlace(int started, List<TourExecution> abandoned)
    {
        return new PlaceStatistics(
            null,
            started,
            started == 0 ? 0 : 100,
            null,
            abandoned.Count(execution => execution.AbandonedAfterKeyPointId() is null),
            false);
    }

    private static PlaceStatistics CalculateKeyPointPlace(KeyPoint keyPoint, IReadOnlyCollection<TourExecution> executions, int started, List<TourExecution> abandoned)
    {
        var timesFromPrevious = new List<TimeSpan>();
        foreach (var execution in executions)
        {
            var completedKeyPoints = execution.CompletedKeyPoints;
            var index = completedKeyPoints.ToList().FindIndex(completed => completed.KeyPointId == keyPoint.Id);
            if (index < 0)
            {
                continue;
            }

            var previousAt = index == 0 ? execution.StartedAt : completedKeyPoints[index - 1].ReachedAt;
            timesFromPrevious.Add(execution.TimeWithoutPauses(previousAt, completedKeyPoints[index].ReachedAt));
        }

        var reached = timesFromPrevious.Count;
        return new PlaceStatistics(
            keyPoint,
            reached,
            started == 0 ? 0 : reached * 100.0 / started,
            AverageOrNull(timesFromPrevious),
            abandoned.Count(execution => execution.AbandonedAfterKeyPointId() == keyPoint.Id),
            false);
    }

    // Every place with the most abandonments is highlighted; with no abandonments, none is.
    private static List<PlaceStatistics> Highlight(List<PlaceStatistics> places)
    {
        var mostAbandonments = places.Max(place => place.Abandonments);
        if (mostAbandonments == 0)
        {
            return places;
        }

        return places
            .Select(place => place with { IsHighlighted = place.Abandonments == mostAbandonments })
            .ToList();
    }

    private static TimeSpan? AverageOrNull(List<TimeSpan> times)
    {
        if (times.Count == 0)
        {
            return null;
        }

        return TimeSpan.FromTicks((long)times.Average(time => time.Ticks));
    }
}
