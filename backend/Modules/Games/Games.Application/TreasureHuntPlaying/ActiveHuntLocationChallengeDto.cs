using Games.Application.Quizzes;

namespace Games.Application.TreasureHuntPlaying;

// Carries the area and the photos, but not the hidden points' locations.
public sealed record ActiveHuntLocationChallengeDto(
    string Name,
    LocationDto Center,
    double RadiusInMeters,
    List<string> PhotoUrls);
