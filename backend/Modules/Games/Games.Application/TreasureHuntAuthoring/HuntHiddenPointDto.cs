using Games.Application.Quizzes;

namespace Games.Application.TreasureHuntAuthoring;

public sealed record HuntHiddenPointDto(
    Guid Id,
    Guid ImageId,
    string ImageUrl,
    LocationDto Location);
