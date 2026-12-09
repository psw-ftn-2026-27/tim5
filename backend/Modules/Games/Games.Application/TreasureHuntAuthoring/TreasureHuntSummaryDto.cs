using Games.Domain.SocialChallenges;

namespace Games.Application.TreasureHuntAuthoring;

public sealed record TreasureHuntSummaryDto(
    Guid Id,
    string Name,
    int Xp,
    int ChallengeCount,
    ChallengeStatus Status);
