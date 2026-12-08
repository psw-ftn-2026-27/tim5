using Games.Domain.SocialChallenges;

namespace Games.Application.TreasureHuntAuthoring;

public sealed record TreasureHuntDto(
    Guid Id,
    string Name,
    string Description,
    int Xp,
    ChallengeStatus Status,
    HuntQuizDto? Quiz,
    List<HuntLocationChallengeSummaryDto> LocationChallenges);
