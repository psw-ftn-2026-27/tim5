using Games.Application.Quizzes;

namespace Games.Application.TreasureHuntAuthoring;

public sealed record HuntQuizDto(
    Guid Id,
    string Name,
    string Instructions,
    LocationDto Location,
    List<QuestionDto> Questions);
