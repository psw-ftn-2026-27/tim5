namespace Games.Application.TreasureHuntPlaying;

// The rest of the outcome is read from the attempt or, once the hunt is completed, from its treasure.
public sealed record HuntLocationCheckResultDto(bool IsHuntCompleted);
