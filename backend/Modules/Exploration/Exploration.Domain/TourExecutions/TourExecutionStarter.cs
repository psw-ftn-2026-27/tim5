using Exploration.Domain.Tours;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.TourExecutions;

// The active execution is the tourist's execution stored as active, on any tour, or null. One left
// without activity for longer than the limit does not count as active and is closed as abandoned.
public static class TourExecutionStarter
{
    public static TourExecution Start(Guid touristId, Tour tour, bool isPurchased, TourExecution? activeExecution, Location startPosition, DateTime startedAt)
    {
        if (!isPurchased)
        {
            throw new DomainException("Only a purchased tour can be started.");
        }
        if (!tour.IsAvailableForExecution())
        {
            throw new DomainException("This tour is not available for execution.");
        }
        CloseOtherActiveExecution(activeExecution, startedAt);

        return new TourExecution(touristId, tour.Id, startPosition, startedAt);
    }

    // The executions are the tourist's own executions of this tour; only the last one started can be continued.
    public static void Resume(Tour tour, bool isPurchased, IReadOnlyCollection<TourExecution> executions, TourExecution? activeExecution, Location position, DateTime at)
    {
        if (!isPurchased)
        {
            throw new DomainException("Only a purchased tour can be continued.");
        }
        if (!tour.IsAvailableForExecution())
        {
            throw new DomainException("This tour is not available for execution.");
        }
        var execution = LastExecution(executions);
        if (execution is null)
        {
            throw new NotFoundException("You have no execution of this tour to continue.");
        }
        CloseOtherActiveExecution(OtherThan(execution, activeExecution), at);

        execution.Resume(position, at);
    }

    // The same rules Resume checks, answered without changing anything.
    public static bool CanResume(Tour tour, bool isPurchased, IReadOnlyCollection<TourExecution> executions, TourExecution? activeExecution, DateTime at)
    {
        var execution = LastExecution(executions);
        if (!isPurchased || !tour.IsAvailableForExecution() || execution is null)
        {
            return false;
        }
        var otherExecution = OtherThan(execution, activeExecution);
        if (otherExecution is not null && !otherExecution.IsAbandonedAt(at))
        {
            return false;
        }

        return execution.IsAbandonedAt(at) && at <= execution.ResumableUntil();
    }

    // Shared by Start and Resume, so the tourist has at most one active execution at any moment.
    private static void CloseOtherActiveExecution(TourExecution? otherExecution, DateTime at)
    {
        if (otherExecution is null)
        {
            return;
        }
        if (!otherExecution.IsAbandonedAt(at))
        {
            throw new DomainException("You already have an active tour.");
        }

        otherExecution.Abandon();
    }

    // Only the last execution the tourist started on a tour can be continued; also used by the queries.
    public static TourExecution? LastExecution(IReadOnlyCollection<TourExecution> executions)
    {
        return executions.MaxBy(execution => execution.StartedAt);
    }

    // The execution being continued may itself be the active one, left without activity; it is not another one.
    private static TourExecution? OtherThan(TourExecution execution, TourExecution? activeExecution)
    {
        return activeExecution is null || activeExecution.Id == execution.Id ? null : activeExecution;
    }
}
