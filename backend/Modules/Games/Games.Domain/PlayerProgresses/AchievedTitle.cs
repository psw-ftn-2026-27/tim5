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
    internal AchievedTitle(Title title, DateTime achievedAt)
    {
        Title = title;
        AchievedAt = achievedAt;
    }
}
