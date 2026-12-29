namespace Games.Application.DeadlineTracking;

public sealed record HuntAttemptDeadlineDto(
    Guid AttemptId,
    Guid HuntId,
    string HuntName,
    DateTime ExpiresAt,
    int SolvedChallengeCount,
    int LocationChallengeCount,
    int DiscoveredPointCount,
    int PointsInActiveChallenge);
