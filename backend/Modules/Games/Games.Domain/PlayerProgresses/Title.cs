namespace Games.Domain.PlayerProgresses;

// The titles and their thresholds are fixed, so they live here and not in the database.
public sealed record Title
{
    public static readonly Title Beginner = new("Početnik", 0);
    public static readonly Title Explorer = new("Istraživač", 100);
    public static readonly Title Tracker = new("Tragač", 500);
    public static readonly Title Adventurer = new("Avanturista", 1500);
    public static readonly Title Legend = new("Legenda", 5000);

    // Ordered by threshold, lowest first.
    public static readonly IReadOnlyList<Title> All = [Beginner, Explorer, Tracker, Adventurer, Legend];

    public string Name { get; private init; }
    public int XpThreshold { get; private init; }

    private Title()
    {
        Name = null!;
    }

    private Title(string name, int xpThreshold)
    {
        Name = name;
        XpThreshold = xpThreshold;
    }
}
