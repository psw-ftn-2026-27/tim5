using Games.Domain.LocationChallengeActivations;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.PlayerProgresses;

public sealed class Goal : Entity
{
    public GoalType Type { get; private set; }
    public int TargetValue { get; private set; }
    public DateTime Deadline { get; private set; }
    public DateTime SetAt { get; private set; }

    // XP or solved location challenges earned after the goal was set and not after its deadline.
    public int Progress { get; private set; }
    public GoalStatus Status { get; private set; }
    public DateTime? FulfilledAt { get; private set; }
    public DateTime? ExpiredAt { get; private set; }

    // Empty once the goal is fulfilled or expired, so a reminder of its deadline is no longer sent.
    public DateTime? ActiveDeadline => Status == GoalStatus.Active ? Deadline : null;

    private Goal() { }

    // Created only through PlayerProgress.SetGoal, which guards the number of active goals.
    internal Goal(GoalType type, int targetValue, DateTime deadline, DateTime now) : base(Guid.NewGuid())
    {
        if (!Enum.IsDefined(type))
        {
            throw new DomainException("A goal requires a known type.");
        }
        Validate(targetValue, deadline, now);

        Type = type;
        TargetValue = targetValue;
        Deadline = deadline;
        SetAt = now;
        Status = GoalStatus.Active;
    }

    // A new target equal to the progress fulfils the goal right away.
    internal void Change(int targetValue, DateTime deadline, DateTime now)
    {
        EnsureActive();
        Validate(targetValue, deadline, now);
        if (targetValue < Progress)
        {
            throw new DomainException("The target value cannot be lower than the current progress.");
        }

        TargetValue = targetValue;
        Deadline = deadline;
        FulfilIfReached(now);
    }

    // A gain before the goal was set or after its deadline does not count, even if the goal has not expired yet.
    internal void Advance(string source, int xp, DateTime earnedAt)
    {
        if (Status != GoalStatus.Active || earnedAt < SetAt || earnedAt > Deadline)
        {
            return;
        }

        if (Type == GoalType.CollectXp)
        {
            Progress += xp;
        }
        else if (Type == GoalType.SolveLocationChallenges && source == LocationChecker.XpSource)
        {
            Progress += 1;
        }
        FulfilIfReached(earnedAt);
    }

    // Does nothing for a goal that is no longer active or whose deadline has not passed,
    // so a late or repeated expiry job changes nothing.
    internal void Expire(DateTime now)
    {
        if (Status != GoalStatus.Active || now < Deadline)
        {
            return;
        }

        Status = GoalStatus.Expired;
        ExpiredAt = now;
    }

    internal void EnsureActive()
    {
        if (Status != GoalStatus.Active)
        {
            throw new DomainException("Only an active goal can be changed or removed.");
        }
    }

    private void FulfilIfReached(DateTime now)
    {
        if (Progress >= TargetValue)
        {
            Status = GoalStatus.Fulfilled;
            FulfilledAt = now;
        }
    }

    private static void Validate(int targetValue, DateTime deadline, DateTime now)
    {
        if (targetValue <= 0)
        {
            throw new DomainException("A goal requires a target value greater than zero.");
        }
        if (deadline <= now)
        {
            throw new DomainException("A goal requires a deadline in the future.");
        }
    }
}
