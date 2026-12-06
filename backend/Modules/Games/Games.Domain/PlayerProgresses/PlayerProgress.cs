using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.PlayerProgresses;

public sealed class PlayerProgress : AggregateRoot
{
    // There is no method that removes a gain, so the total XP never drops and an achieved title is never lost.
    private readonly List<XpGain> _xpGains = [];
    private readonly List<AchievedTitle> _achievedTitles = [];

    public Guid UserId { get; private set; }
    public IReadOnlyList<XpGain> XpGains => _xpGains;
    public IReadOnlyList<AchievedTitle> AchievedTitles => _achievedTitles;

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
    }
}
