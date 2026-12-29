namespace Games.Domain.PlayerProgresses;

public sealed record AchievedTitle
{
    public Title Title { get; private init; }
    public DateTime AchievedAt { get; private init; }

    private AchievedTitle()
    {
        Title = null!;
    }

    // Created only through PlayerProgress.EarnXp, when a gain crosses the title's threshold.
    // Holds its own copy of the title, because EF Core stores an owned object for only one owner: players who achieve
    // the same title in one save (a race team) would otherwise share one object and all but one would lose the title.
    internal AchievedTitle(Title title, DateTime achievedAt)
    {
        Title = title with { };
        AchievedAt = achievedAt;
    }
}
