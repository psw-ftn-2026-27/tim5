using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.PlayerProgresses;

public sealed class PlayerProgress : AggregateRoot
{
    private const int MaxActiveGoals = 5;

    // There is no method that removes a gain, so the total XP never drops and an achieved title is never lost.
    private readonly List<XpGain> _xpGains = [];
    private readonly List<AchievedTitle> _achievedTitles = [];
    private readonly List<Goal> _goals = [];

    public Guid UserId { get; private set; }
    public IReadOnlyList<XpGain> XpGains => _xpGains;
    public IReadOnlyList<AchievedTitle> AchievedTitles => _achievedTitles;
    public IReadOnlyList<Goal> Goals => _goals;

    public int TotalXp => _xpGains.Sum(gain => gain.Xp);

    // The highest title whose threshold is not above the total XP.
    public Title CurrentTitle => Title.All.Last(title => title.XpThreshold <= TotalXp);

    // Null when the player holds the highest title.
    public Title? NextTitle => Title.All.FirstOrDefault(title => title.XpThreshold > TotalXp);

    private PlayerProgress() { }

    public PlayerProgress(Guid userId)
        : base(Guid.NewGuid())
    {
        UserId = userId;
    }

    // One gain can cross several thresholds; each crossed title is recorded with the time of this gain.
    // Početnik has threshold 0, which no gain crosses, so it never enters the title history.
    // The same gain advances every active goal it counts toward.
    public void EarnXp(string source, Guid sourceId, int xp, DateTime now)
    {
        if (string.IsNullOrWhiteSpace(source))
        {
            throw new DomainException("An XP gain requires a source.");
        }
        if (xp <= 0)
        {
            throw new DomainException("An XP gain requires more than zero XP.");
        }
        if (_xpGains.Any(gain => gain.Source == source && gain.SourceId == sourceId))
        {
            throw new DomainException("This XP has already been earned.");
        }

        var totalXpBefore = TotalXp;
        _xpGains.Add(new XpGain(source, sourceId, xp, now));
        var totalXpAfter = TotalXp;

        foreach (var title in Title.All.Where(title => title.XpThreshold > totalXpBefore && title.XpThreshold <= totalXpAfter))
        {
            _achievedTitles.Add(new AchievedTitle(title, now));
        }

        foreach (var goal in _goals)
        {
            goal.Advance(source, xp, now);
        }
    }

    // A fulfilled or expired goal does not take one of the active places.
    public Goal SetGoal(GoalType type, int targetValue, DateTime deadline, DateTime now)
    {
        if (_goals.Count(goal => goal.Status == GoalStatus.Active) >= MaxActiveGoals)
        {
            throw new DomainException($"A player can have at most {MaxActiveGoals} active goals.");
        }

        var goal = new Goal(type, targetValue, deadline, now);
        _goals.Add(goal);
        return goal;
    }

    public void ChangeGoal(Guid goalId, int targetValue, DateTime deadline, DateTime now)
    {
        GetGoal(goalId).Change(targetValue, deadline, now);
    }

    public void RemoveGoal(Guid goalId)
    {
        var goal = GetGoal(goalId);
        goal.EnsureActive();

        _goals.Remove(goal);
    }

    public void ExpireGoal(Guid goalId, DateTime now)
    {
        GetGoal(goalId).Expire(now);
    }

    // Removed goals are gone, so only fulfilled and expired goals count; active goals are not finished yet.
    public GoalStatisticsSummary GoalStatistics()
    {
        var byType = Enum.GetValues<GoalType>()
            .Select(type => new GoalTypeStatistics(type, FulfilledPercentage(type)))
            .ToList();

        var fulfilled = _goals.Where(goal => goal.Status == GoalStatus.Fulfilled).ToList();
        double? averageFulfillmentHours = fulfilled.Count == 0
            ? null
            : fulfilled.Average(goal => (goal.FulfilledAt!.Value - goal.SetAt).TotalHours);

        return new GoalStatisticsSummary(byType, averageFulfillmentHours);
    }

    private double? FulfilledPercentage(GoalType type)
    {
        var fulfilledCount = _goals.Count(goal => goal.Type == type && goal.Status == GoalStatus.Fulfilled);
        var expiredCount = _goals.Count(goal => goal.Type == type && goal.Status == GoalStatus.Expired);
        if (fulfilledCount + expiredCount == 0)
        {
            return null;
        }

        return 100.0 * fulfilledCount / (fulfilledCount + expiredCount);
    }

    private Goal GetGoal(Guid goalId)
    {
        var goal = _goals.FirstOrDefault(goal => goal.Id == goalId);
        if (goal is null)
        {
            throw new NotFoundException($"Goal {goalId} does not exist.");
        }
        return goal;
    }
}
