namespace Games.Application.TreasureHuntPlaying;

// The quiz is the active challenge of a newly started attempt.
public sealed record HuntAttemptDto(
    Guid HuntId,
    string HuntName,
    DateTime StartedAt,
    ActiveHuntQuizDto Quiz);
