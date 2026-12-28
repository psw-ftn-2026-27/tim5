using Games.Application.TreasureHunts;

namespace Games.Application.TreasureHuntPlaying;

// Exactly one of Quiz and LocationChallenge is set: the attempt's active challenge.
public sealed record HuntAttemptDto(
    Guid HuntId,
    string HuntName,
    DateTime StartedAt,
    ActiveHuntQuizDto? Quiz,
    ActiveHuntLocationChallengeDto? LocationChallenge);
