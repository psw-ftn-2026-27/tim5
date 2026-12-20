namespace Games.Application.TreasureHuntPlaying;

// One selected answer per question, in the order of the questions, as its position among the question's answers.
public sealed record QuizSubmissionDto(List<int> SelectedAnswers);
