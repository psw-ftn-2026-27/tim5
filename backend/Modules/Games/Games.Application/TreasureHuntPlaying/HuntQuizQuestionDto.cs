namespace Games.Application.TreasureHuntPlaying;

// Only the texts of the offered answers, in order: which one is correct never reaches the user.
public sealed record HuntQuizQuestionDto(string Text, List<string> Answers);
