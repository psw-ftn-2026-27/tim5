namespace Games.Domain.PlayerProgresses;

public sealed record XpGain
{
    public string Source { get; private init; }
    public Guid SourceId { get; private init; }
    public int Xp { get; private init; }
    public DateTime EarnedAt { get; private init; }

    private XpGain()
    {
        Source = null!;
    }

    // Created only through PlayerProgress.EarnXp, which checks the XP and the source.
    internal XpGain(string source, Guid sourceId, int xp, DateTime earnedAt)
    {
        Source = source;
        SourceId = sourceId;
        Xp = xp;
        EarnedAt = earnedAt;
    }
}
