using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.TreasureHuntAttempts;

// One attempt is one aggregate: an interrupted attempt stays stored, and a new attempt is a new aggregate.
public sealed class TreasureHuntAttempt : AggregateRoot
{
    private static readonly TimeSpan TimeForNextChallenge = TimeSpan.FromHours(24);

    // Only the points of the active location challenge; emptied when the next challenge becomes active.
    private readonly List<Guid> _discoveredPointIds = [];

    public Guid UserId { get; private set; }
    public Guid HuntId { get; private set; }
    public DateTime StartedAt { get; private set; }
    // The deadline for solving the next challenge; solving a challenge moves it.
    public DateTime ExpiresAt { get; private set; }
    public AttemptStatus Status { get; private set; }
    // 0 means the quiz is active; n means the location challenge with order number n is active.
    public int SolvedChallengeCount { get; private set; }
    // The radius of the active location challenge's area, stored so the user sees the same circle until they solve it.
    // Empty while the quiz is active.
    public double? AreaRadius { get; private set; }
    public IReadOnlyList<Guid> DiscoveredPointIds => _discoveredPointIds;
    // Empty until the last location challenge is solved.
    public DateTime? CompletedAt { get; private set; }
    // Empty until the hunt is archived with this attempt in one of the first three places of its leaderboard.
    public Badge? Badge { get; private set; }

    public TimeSpan? Duration => CompletedAt - StartedAt;

    // Empty once the attempt is completed or interrupted, so a reminder of its deadline is no longer sent.
    public DateTime? ActiveDeadline => Status == AttemptStatus.Started ? ExpiresAt : null;

    private TreasureHuntAttempt() { }

    // Created only through TreasureHunt.Start, which checks the hunt and the user's distance from its quiz.
    internal TreasureHuntAttempt(Guid userId, Guid huntId, DateTime startedAt)
        : base(Guid.NewGuid())
    {
        UserId = userId;
        HuntId = huntId;
        StartedAt = startedAt;
        ExpiresAt = startedAt + TimeForNextChallenge;
        Status = AttemptStatus.Started;
    }

    // Abandoning and expiring end in the same state, because the user sees only that the attempt was interrupted.
    public void Abandon()
    {
        if (Status != AttemptStatus.Started)
        {
            throw new DomainException("Only a started attempt can be abandoned.");
        }

        Status = AttemptStatus.Interrupted;
    }

    // Called by HuntQuizSolver only for a solved quiz. The first location challenge becomes active,
    // and the time for solving it starts again.
    public void SolveQuiz(double areaRadius, DateTime now)
    {
        if (Status != AttemptStatus.Started)
        {
            throw new DomainException("The quiz can be solved only in a started attempt.");
        }
        if (SolvedChallengeCount > 0)
        {
            throw new DomainException("You have already solved the quiz of this treasure hunt.");
        }

        SolvedChallengeCount++;
        AreaRadius = areaRadius;
        ExpiresAt = now + TimeForNextChallenge;
    }

    // Called by HuntLocationChecker, which decides which point of the active challenge is discovered.
    // nextAreaRadius is empty when the active challenge is the last one: solving it completes the attempt.
    // Solving any other challenge makes the next one active, and the time for solving it starts again.
    public void DiscoverPoint(Guid pointId, int pointCount, double? nextAreaRadius, DateTime now)
    {
        if (Status != AttemptStatus.Started)
        {
            throw new DomainException("Hidden points can be discovered only in a started attempt.");
        }
        if (now >= ExpiresAt)
        {
            throw new DomainException("The time for solving this challenge has run out.");
        }

        _discoveredPointIds.Add(pointId);
        if (_discoveredPointIds.Count < pointCount)
        {
            return;
        }

        if (nextAreaRadius is null)
        {
            Status = AttemptStatus.Completed;
            CompletedAt = now;
            return;
        }

        SolvedChallengeCount++;
        AreaRadius = nextAreaRadius;
        _discoveredPointIds.Clear();
        ExpiresAt = now + TimeForNextChallenge;
    }

    // Called by TreasureHuntArchiver, which decides the place from the hunt's leaderboard.
    public void AwardBadge(int place, DateTime now)
    {
        if (Status != AttemptStatus.Completed)
        {
            throw new DomainException("A badge can be awarded only for a completed attempt.");
        }
        if (Badge is not null)
        {
            throw new DomainException("This attempt already has a badge.");
        }

        Badge = new Badge(place, now);
    }

    // Changes only a started attempt whose deadline has passed, so the expiry job may run late or more than once.
    public void Expire(DateTime now)
    {
        if (Status != AttemptStatus.Started || now < ExpiresAt)
        {
            return;
        }

        Status = AttemptStatus.Interrupted;
    }
}
