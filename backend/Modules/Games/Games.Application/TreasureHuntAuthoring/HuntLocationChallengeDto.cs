using Games.Application.Quizzes;
using Games.Domain.SocialChallenges;

namespace Games.Application.TreasureHuntAuthoring;

public sealed record HuntLocationChallengeDto(
    Guid Id,
    string Name,
    int OrderNumber,
    LocationDto StartLocation,
    List<HuntHiddenPointDto> HiddenPoints,
    ChallengeStatus HuntStatus);
