using Games.Domain.TreasureHunts;

namespace Games.Domain.TreasureHuntAttempts;

public static class HuntQuizSolver
{
    private const int FirstLocationChallenge = 1;

    // A failed submission changes nothing, so the quiz can be retried without limit and the deadline stays where it was.
    // A solved quiz makes the first location challenge active, with its area computed once, here.
    public static QuizResult Submit(
        TreasureHunt hunt,
        TreasureHuntAttempt attempt,
        IReadOnlyList<int> selectedAnswers,
        double extraMeters,
        DateTime now)
    {
        var result = hunt.GradeQuiz(selectedAnswers);
        if (result.IsSolved)
        {
            attempt.SolveQuiz(hunt.AreaRadiusOf(FirstLocationChallenge, extraMeters), now);
        }

        return result;
    }
}
