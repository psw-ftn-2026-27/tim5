namespace Games.Application.TreasureHuntPlaying;

// Titles holds the titles the hunt's XP achieved when the attempt was completed; it is empty when there are none.
public sealed record TreasureDto(string HuntName, double DurationInMinutes, int Xp, List<string> Titles);
