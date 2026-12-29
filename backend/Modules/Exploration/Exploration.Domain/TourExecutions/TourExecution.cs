using Exploration.Domain.Tours;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.TourExecutions;

public sealed class TourExecution : AggregateRoot
{
    public static readonly TimeSpan InactivityLimit = TimeSpan.FromHours(24);

    private readonly List<CompletedKeyPoint> _completedKeyPoints = [];
    private readonly List<RecordedPosition> _recordedPositions = [];

    public Guid TouristId { get; private set; }
    public Guid TourId { get; private set; }
    public TourExecutionStatus Status { get; private set; }
    public Location StartPosition { get; private set; }
    public DateTime StartedAt { get; private set; }
    public DateTime? EndedAt { get; private set; }
    public DateTime LastActivity { get; private set; }
    public decimal CompletionPercentage { get; private set; }
    public IReadOnlyList<CompletedKeyPoint> CompletedKeyPoints => _completedKeyPoints;

    // In the order the tourist moved, starting from the start position. Empty for an execution
    // started before positions were recorded.
    public IReadOnlyList<RecordedPosition> RecordedPositions => _recordedPositions;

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
        _recordedPositions.Add(new RecordedPosition(startPosition, startedAt));
    }

    // Called by TourProgress on every position check.
    public void RecordPosition(Location position, DateTime at)
    {
        EnsureActive();

        _recordedPositions.Add(new RecordedPosition(position, at));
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

    // The execution ends at its last activity, not when the tourist abandons it.
    public void Abandon()
    {
        if (Status != TourExecutionStatus.Active)
        {
            throw new DomainException("Only an active tour execution can be abandoned.");
        }

        Status = TourExecutionStatus.Abandoned;
        EndedAt = LastActivity;
    }

    // Measured to the last activity in every state, so an execution left without activity
    // does not keep growing.
    public TimeSpan Duration()
    {
        return LastActivity - StartedAt;
    }

    // The sum of the distances between consecutive recorded positions; null without recorded positions.
    public double? DistanceCovered()
    {
        if (_recordedPositions.Count == 0)
        {
            return null;
        }

        double distance = 0;
        for (var index = 1; index < _recordedPositions.Count; index++)
        {
            distance += _recordedPositions[index - 1].Location.DistanceTo(_recordedPositions[index].Location);
        }
        return distance;
    }

    // An active execution left without activity for longer than the limit counts as abandoned, but stays active.
    public bool IsAbandonedAt(DateTime at)
    {
        return Status == TourExecutionStatus.Abandoned
            || (Status == TourExecutionStatus.Active && at - LastActivity > InactivityLimit);
    }

    // The rest of the tour stays hidden while the execution is active, because key points are hidden during a tour.
    public bool RevealsPlannedPath(DateTime at)
    {
        return Status == TourExecutionStatus.Completed || IsAbandonedAt(at);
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
