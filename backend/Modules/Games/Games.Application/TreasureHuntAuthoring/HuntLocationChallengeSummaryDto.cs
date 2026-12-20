using Games.Application.Quizzes;

namespace Games.Application.TreasureHuntAuthoring;

public sealed record HuntLocationChallengeSummaryDto(
    Guid Id,
    string Name,
    int OrderNumber,
    LocationDto StartLocation);
