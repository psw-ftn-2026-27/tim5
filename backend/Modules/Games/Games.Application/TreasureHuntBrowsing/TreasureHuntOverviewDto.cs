using Games.Application.Quizzes;
using Games.Domain.TreasureHuntAttempts;

namespace Games.Application.TreasureHuntBrowsing;

// StartPoint is the quiz's location. LastAttemptStatus is null when the user has never started the hunt.
public sealed record TreasureHuntOverviewDto(
    Guid Id,
    string Name,
    string Description,
    int Xp,
    LocationDto? StartPoint,
    AttemptStatus? LastAttemptStatus);
