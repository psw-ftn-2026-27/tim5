using Exploration.Domain.Tours;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.TourExecutions;

public sealed class TourExecution : AggregateRoot
{
    private static readonly TimeSpan InactivityLimit = TimeSpan.FromHours(24);

    private readonly List<CompletedKeyPoint> _completedKeyPoints = [];

    public Guid TouristId { get; private set; }
    public Guid TourId { get; private set; }
    public TourExecutionStatus Status { get; private set; }
    public Location StartPosition { get; private set; }
    public DateTime StartedAt { get; private set; }
    public DateTime? EndedAt { get; private set; }
    public DateTime LastActivity { get; private set; }
    public decimal CompletionPercentage { get; private set; }
    public IReadOnlyList<CompletedKeyPoint> CompletedKeyPoints => _completedKeyPoints;

    private TourExecution()
    {
        StartPosition = null!;
    }

    // Created through TourExecutionStarter, which checks the rules spanning the tour and other executions.
    public TourExecution(Guid touristId, Guid tourId, Location startPosition, DateTime startedAt)
        : base(Guid.NewGuid())
    {
        if (startPosition is null)
        {
            throw new DomainException("A tour execution requires a start position.");
        }

        TouristId = touristId;
        TourId = tourId;
        StartPosition = startPosition;
        StartedAt = startedAt;
        LastActivity = startedAt;
        Status = TourExecutionStatus.Active;
    }

    public void RecordActivity(DateTime at)
    {
        EnsureActive();

        LastActivity = at;
    }

    // Called by TourProgress, which decides from the tour which key point is reached, whether it is
    // the last one, and how many key points the tour has.
    public void CompleteKeyPoint(Guid keyPointId, DateTime reachedAt, bool isLastKeyPoint, int keyPointCount)
    {
        EnsureActive();

        _completedKeyPoints.Add(new CompletedKeyPoint(keyPointId, reachedAt));
        CompletionPercentage = _completedKeyPoints.Count * 100m / keyPointCount;
        if (isLastKeyPoint)
        {
            Status = TourExecutionStatus.Completed;
            EndedAt = reachedAt;
        }
    }

    public void Abandon(DateTime abandonedAt)
    {
        if (Status != TourExecutionStatus.Active)
        {
            throw new DomainException("Only an active tour execution can be abandoned.");
        }

        Status = TourExecutionStatus.Abandoned;
        EndedAt = abandonedAt;
    }

    // An active execution left without activity for longer than the limit counts as abandoned, but stays active.
    public bool IsAbandonedAt(DateTime at)
    {
        return Status == TourExecutionStatus.Abandoned
            || (Status == TourExecutionStatus.Active && at - LastActivity > InactivityLimit);
    }

    // The key point after which an abandoned execution stopped; null means before the first key point.
    public Guid? AbandonedAfterKeyPointId()
    {
        return _completedKeyPoints.Count == 0 ? null : _completedKeyPoints[^1].KeyPointId;
    }

    private void EnsureActive()
    {
        if (Status != TourExecutionStatus.Active)
        {
            throw new DomainException("The tour execution is no longer active.");
        }
    }
}
