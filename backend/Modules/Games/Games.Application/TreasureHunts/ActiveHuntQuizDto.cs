using Games.Application.Quizzes;

namespace Games.Application.TreasureHunts;

public sealed record ActiveHuntQuizDto(
    string Name,
    string Instructions,
    LocationDto Location,
    List<HuntQuizQuestionDto> Questions);
