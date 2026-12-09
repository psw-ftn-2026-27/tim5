using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.TourReviews;

public static class TourReviewer
{
    private const decimal MinimumCompletionPercentage = 35;
    private static readonly TimeSpan ActivityLimit = TimeSpan.FromDays(7);

    public static TourReview Write(
        Guid touristId,
        Tour tour,
        bool isPurchased,
        IReadOnlyCollection<TourExecution> executions,
        bool hasReview,
        Rating rating,
        string comment,
        List<Guid> imageIds,
        DateTime at)
    {
        EnsureAllowed(tour, isPurchased, executions, at);
        if (hasReview)
        {
            throw new DomainException("You have already reviewed this tour.");
        }

        return new TourReview(tour.Id, touristId, rating, comment, imageIds, HighestCompletionPercentage(executions), at);
    }

    public static void Edit(
        TourReview review,
        Tour tour,
        bool isPurchased,
        IReadOnlyCollection<TourExecution> executions,
        Rating rating,
        string comment,
        List<Guid> imageIds,
        DateTime at)
    {
        EnsureAllowed(tour, isPurchased, executions, at);

        review.Change(rating, comment, imageIds, at);
    }

    // Why the tourist may not write or edit a review of the tour, or null when they may.
    // The executions are the tourist's own executions of this tour.
    public static string? RefusalReason(Tour tour, bool isPurchased, IReadOnlyCollection<TourExecution> executions, DateTime at)
    {
        if (!isPurchased)
        {
            return "Only a tourist who purchased the tour can review it.";
        }
        if (tour.Status != TourStatus.Published)
        {
            return "Only a published tour can be reviewed.";
        }
        if (HighestCompletionPercentage(executions) <= MinimumCompletionPercentage)
        {
            return $"You have to complete more than {MinimumCompletionPercentage}% of the tour to review it.";
        }

        var lastStarted = executions.MaxBy(execution => execution.StartedAt)!;
        if (at - lastStarted.LastActivity > ActivityLimit)
        {
            return $"More than {ActivityLimit.Days} days have passed since your last activity on this tour.";
        }

        return null;
    }

    private static void EnsureAllowed(Tour tour, bool isPurchased, IReadOnlyCollection<TourExecution> executions, DateTime at)
    {
        var refusalReason = RefusalReason(tour, isPurchased, executions, at);
        if (refusalReason is not null)
        {
            throw new DomainException(refusalReason);
        }
    }

    private static decimal HighestCompletionPercentage(IReadOnlyCollection<TourExecution> executions)
    {
        return executions.Select(execution => execution.CompletionPercentage).DefaultIfEmpty(0).Max();
    }
}
