using Games.Application.Quizzes;
using Games.Domain.TreasureHuntAttempts;

namespace Games.Application.TreasureHuntBrowsing;

// Price is null for a free hunt. StartPoint is null when the user may not play the hunt.
// LastAttemptStatus is null when the user has never started the hunt.
public sealed record TreasureHuntDetailsDto(
    Guid Id,
    string Name,
    string Description,
    int Xp,
    int? Price,
    bool CanPlay,
    LocationDto? StartPoint,
    AttemptStatus? LastAttemptStatus);
