using Games.Domain.TreasureHuntAttempts;

namespace Games.Application.TreasureHuntBrowsing;

// LastAttemptStatus is null when the user has never started the hunt.
public sealed record PublishedTreasureHuntDto(
    Guid Id,
    string Name,
    string Description,
    int Xp,
    AttemptStatus? LastAttemptStatus);
