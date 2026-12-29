using Exploration.Domain.Tours;

namespace Exploration.Domain.TourExecutions;

public static class ExplorationStatistics
{
    private const int FavouriteTagCount = 3;

    // Calculated over the executions of one tourist and the tours of the completed ones.
    // The current time is passed in, because whether an active execution counts as abandoned depends on it.
    public static ExplorationSummary Calculate(IReadOnlyCollection<TourExecution> executions, IReadOnlyCollection<Tour> tours, DateTime now)
    {
        var completed = executions.Where(execution => execution.Status == TourExecutionStatus.Completed).ToList();
        var abandoned = executions.Count(execution => execution.IsAbandonedAt(now));

        return new ExplorationSummary(
            completed.Count,
            abandoned,
            CompletionPercentage(completed.Count, abandoned),
            executions.Sum(execution => execution.DistanceCovered() ?? 0),
            AverageOrNull(completed.Select(execution => execution.Duration()).ToList()),
            FavouriteTags(completed, tours));
    }

    // Active executions count neither as completed nor as abandoned, so they do not count here.
    private static double CompletionPercentage(int completed, int abandoned)
    {
        var finished = completed + abandoned;
        return finished == 0 ? 0 : completed * 100.0 / finished;
    }

    // Executions are counted, so a tour completed twice brings its tags twice.
    private static List<string> FavouriteTags(List<TourExecution> completed, IReadOnlyCollection<Tour> tours)
    {
        return completed
            .SelectMany(execution => tours.Where(tour => tour.Id == execution.TourId).SelectMany(tour => tour.Tags))
            .GroupBy(tag => tag)
            .OrderByDescending(group => group.Count())
            .ThenBy(group => group.Key, StringComparer.Ordinal)
            .Take(FavouriteTagCount)
            .Select(group => group.Key)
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
