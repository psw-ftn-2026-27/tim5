using Games.Domain.TreasureHuntAttempts;

namespace Games.Application.TreasureHuntBrowsing;

// Price is null for a free hunt. LastAttemptStatus is null when the user has never started the hunt.
public sealed record TreasureHuntCardDto(
    Guid Id,
    string Name,
    string Description,
    int Xp,
    int? Price,
    AttemptStatus? LastAttemptStatus);
