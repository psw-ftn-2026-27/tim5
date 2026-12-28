using Games.Domain.HuntRaces;
using Games.Domain.Quizzes;
using Games.Domain.TreasureHunts;
using Shared.Domain.Exceptions;

namespace Games.Domain.TeamRuns;

public static class RaceQuizSolver
{
    private const int FirstLocationChallenge = 1;

    // Only a member near the quiz, from the distance a solo attempt is started from, may submit the answers.
    // A failed submission changes nothing, so the quiz can be retried while the race runs.
    public static QuizResult Submit(
        TreasureHunt hunt,
        HuntRace race,
        TeamRun run,
        Guid userId,
        Location position,
        IReadOnlyList<int> selectedAnswers,
        double extraMeters,
        DateTime now)
    {
        if (race.Status != RaceStatus.Running)
        {
            throw new DomainException("Steps can be solved only while the race is running.");
        }
        if (position.DistanceTo(hunt.Quiz!.Location) > TreasureHunt.StartDistanceInMeters)
        {
            throw new DomainException($"Come within {TreasureHunt.StartDistanceInMeters} m of the quiz to submit its answers.");
        }

        var result = hunt.GradeQuiz(selectedAnswers);
        if (result.IsSolved)
        {
            run.SolveQuiz(userId, hunt.AreaRadiusOf(FirstLocationChallenge, extraMeters), now);
        }

        return result;
    }
}
