using Games.Application.Quizzes;

namespace Games.Application.HuntChallengeAuthoring;

public sealed record HuntQuizInputDto(
    string Name,
    string Instructions,
    LocationDto Location,
    List<QuestionDto> Questions);
