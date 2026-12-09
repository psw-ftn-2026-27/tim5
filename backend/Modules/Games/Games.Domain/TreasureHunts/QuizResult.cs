namespace Games.Domain.TreasureHunts;

// Not stored: a failed submission changes nothing, so its result is shown only right after it.
public sealed record QuizResult
{
    public int CorrectCount { get; private init; }
    public int QuestionCount { get; private init; }
    // At least half of the questions answered correctly; compared in whole numbers, so 2 of 4 is exactly half.
    public bool IsSolved => CorrectCount * 2 >= QuestionCount;

    public QuizResult(int correctCount, int questionCount)
    {
        CorrectCount = correctCount;
        QuestionCount = questionCount;
    }
}
