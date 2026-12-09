using Games.Application.Quizzes;

namespace Games.Application.TreasureHuntPlaying;

// Carries the area and the photos, but not the hidden points' locations.
// OrderNumber of ChallengeCount is the user's progress through the hunt's location challenges.
public sealed record ActiveHuntLocationChallengeDto(
    string Name,
    int OrderNumber,
    int ChallengeCount,
    LocationDto Center,
    double RadiusInMeters,
    List<HuntHiddenPointPhotoDto> Photos);
