using Exploration.Domain.Tours;

namespace Exploration.Domain.TourExecutions;

public static class TourProgress
{
    private const double NearbyDistanceInMeters = 20;

    // Only the next key point by order can be reached; being near any other one is not recorded.
    public static void CheckPosition(TourExecution execution, Tour tour, Location position, DateTime checkedAt)
    {
        execution.RecordPosition(position, checkedAt);

        var completedKeyPointIds = execution.CompletedKeyPoints.Select(completed => completed.KeyPointId).ToList();
        var nextKeyPoint = tour.NextKeyPoint(completedKeyPointIds);
        if (nextKeyPoint is null || position.DistanceTo(nextKeyPoint.Location) > NearbyDistanceInMeters)
        {
            return;
        }

        completedKeyPointIds.Add(nextKeyPoint.Id);
        var isLastKeyPoint = tour.NextKeyPoint(completedKeyPointIds) is null;
        execution.CompleteKeyPoint(nextKeyPoint.Id, checkedAt, isLastKeyPoint, tour.KeyPoints.Count);
    }

    // Every key point after the last reached one, by order; none unless the execution counts as abandoned.
    public static List<KeyPoint> MissedKeyPoints(TourExecution execution, Tour tour, DateTime at)
    {
        if (!execution.IsAbandonedAt(at))
        {
            return [];
        }

        var lastReachedId = execution.AbandonedAfterKeyPointId();
        var lastReachedOrder = lastReachedId is null
            ? 0
            : tour.KeyPoints.Single(keyPoint => keyPoint.Id == lastReachedId).Order;

        return tour.KeyPoints
            .Where(keyPoint => keyPoint.Order > lastReachedOrder)
            .OrderBy(keyPoint => keyPoint.Order)
            .ToList();
    }
}
