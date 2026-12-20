using Games.Application.Quizzes;

namespace Games.Application.TreasureHuntPlaying;

public sealed record ActiveHuntQuizDto(
    string Name,
    string Instructions,
    LocationDto Location,
    List<HuntQuizQuestionDto> Questions);
