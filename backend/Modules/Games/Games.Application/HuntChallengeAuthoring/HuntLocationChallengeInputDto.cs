using Games.Application.Quizzes;

namespace Games.Application.HuntChallengeAuthoring;

public sealed record HuntLocationChallengeInputDto(
    string Name,
    LocationDto StartLocation);
