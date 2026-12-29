using Exploration.Domain.Tours;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.TourExecutions;

public sealed class TourExecution : AggregateRoot
{
    public static readonly TimeSpan InactivityLimit = TimeSpan.FromHours(24);
    public static readonly TimeSpan ResumeLimit = TimeSpan.FromDays(7);

    private readonly List<CompletedKeyPoint> _completedKeyPoints = [];
    private readonly List<RecordedPosition> _recordedPositions = [];
    private readonly List<Pause> _pauses = [];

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

    // One for every time the execution was continued, in order.
    public IReadOnlyList<Pause> Pauses => _pauses;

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

    // Called by TourProgress on every position check. An execution left without activity for longer
    // than the limit is not brought back by a position check; the tourist has to continue it.
    public void RecordPosition(Location position, DateTime at)
    {
        EnsureActive();
        if (IsAbandonedAt(at))
        {
            throw new DomainException("This tour has been without activity for too long. Continue it from the tour preview.");
        }

        AddPosition(position, at);
    }

    // Called by TourExecutionStarter, which checks the rules spanning the tour and other executions.
    // The position starts a new part of the path, and the time since the last activity becomes a pause.
    public void Resume(Location position, DateTime at)
    {
        if (!IsAbandonedAt(at))
        {
            throw new DomainException("Only an abandoned tour execution can be continued.");
        }
        if (at > ResumableUntil())
        {
            throw new DomainException("This tour can no longer be continued.");
        }

        _pauses.Add(new Pause(LastActivity, at));
        Status = TourExecutionStatus.Active;
        EndedAt = null;
        AddPosition(position, at);
    }

    public DateTime ResumableUntil()
    {
        return LastActivity + ResumeLimit;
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

    // The execution ends at its last activity, not when the tourist abandons it. Also called by
    // TourExecutionStarter to close an execution left without activity.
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
    // does not keep growing; the pauses do not count.
    public TimeSpan Duration()
    {
        return TimeWithoutPauses(StartedAt, LastActivity);
    }

    // The time between the two moments, without the parts of the pauses that fall between them.
    public TimeSpan TimeWithoutPauses(DateTime from, DateTime to)
    {
        var time = to - from;
        foreach (var pause in _pauses)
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

    // The recorded positions split into parts; a new part starts after every pause.
    public List<List<RecordedPosition>> PathParts()
    {
        var parts = new List<List<RecordedPosition>>();
        RecordedPosition? previous = null;
        foreach (var recorded in _recordedPositions)
        {
            if (previous is null || IsPausedBetween(previous.RecordedAt, recorded.RecordedAt))
            {
                parts.Add([]);
            }
            parts[^1].Add(recorded);
            previous = recorded;
        }
        return parts;
    }

    // The sum of the distances between consecutive recorded positions of each part, without the
    // distance from the end of one part to the start of the next; null without recorded positions.
    public double? DistanceCovered()
    {
        if (_recordedPositions.Count == 0)
        {
            return null;
        }

        double distance = 0;
        foreach (var part in PathParts())
        {
            for (var index = 1; index < part.Count; index++)
            {
                distance += part[index - 1].Location.DistanceTo(part[index].Location);
            }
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

    private void AddPosition(Location position, DateTime at)
    {
        _recordedPositions.Add(new RecordedPosition(position, at));
        LastActivity = at;
    }

    private bool IsPausedBetween(DateTime from, DateTime to)
    {
        return _pauses.Any(pause => pause.From >= from && pause.To <= to);
    }

    private void EnsureActive()
    {
        if (Status != TourExecutionStatus.Active)
        {
            throw new DomainException("The tour execution is no longer active.");
        }
    }
}
