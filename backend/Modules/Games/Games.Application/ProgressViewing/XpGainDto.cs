namespace Games.Application.ProgressViewing;

public sealed record XpGainDto(string Source, Guid SourceId, int Xp, DateTime EarnedAt);
