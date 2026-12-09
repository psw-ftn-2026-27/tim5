using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.TreasureHuntAttempts;

// One attempt is one aggregate: an interrupted attempt stays stored, and a new attempt is a new aggregate.
public sealed class TreasureHuntAttempt : AggregateRoot
{
    private static readonly TimeSpan TimeForNextChallenge = TimeSpan.FromHours(24);

    public Guid UserId { get; private set; }
    public Guid HuntId { get; private set; }
    public DateTime StartedAt { get; private set; }
    // The deadline for solving the next challenge; solving a challenge will move it.
    public DateTime ExpiresAt { get; private set; }
    public AttemptStatus Status { get; private set; }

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
