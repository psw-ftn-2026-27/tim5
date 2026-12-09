using FluentAssertions;
using Games.Domain.Quizzes;
using Games.Domain.TreasureHuntAttempts;
using Games.Domain.TreasureHunts;
using Xunit;

namespace Games.Tests.Unit.TreasureHuntAttempts;

public class HuntQuizSolverTests
{
    // One degree of latitude on the sphere Location.DistanceTo uses.
    private const double MetersPerDegreeOfLatitude = 6_371_000 * Math.PI / 180;

    private static readonly Location QuizLocation = new(45.2517, 19.8628);
    private static readonly Location GatesStart = new(45.2522, 19.8615);
    private static readonly Location TunnelsStart = new(45.2509, 19.8641);
    private static readonly DateTime StartedAt = new(2026, 12, 9, 12, 0, 0, DateTimeKind.Utc);

    // The tunnels are added second and moved to order number 1, so the first location challenge
    // is not the first one in the list. The tunnels' farthest hidden point is 80 m from their start.
    private static TreasureHunt CreatePublishedHunt()
    {
        var hunt = new TreasureHunt("Blago tvrđave", "Pronađite skriveno blago tvrđave.", 150);
        hunt.AddQuiz("Tajne tvrđave", "Odgovorite na pitanja.", QuizLocation,
            [new Question("Koliko hodnika ima tvrđava?", [new Answer("Oko 16 km", true), new Answer("Oko 2 km", false)])]);
        hunt.AddLocationChallenge("Kapije tvrđave", GatesStart);
        hunt.AddLocationChallenge("Podzemni hodnici", TunnelsStart);
        hunt.MoveLocationChallenge(hunt.LocationChallenges[1].Id, 1);
        hunt.AddHiddenPoint(hunt.LocationChallenges[0].Id, Guid.NewGuid(), NorthOf(GatesStart, 300));
        hunt.AddHiddenPoint(hunt.LocationChallenges[1].Id, Guid.NewGuid(), NorthOf(TunnelsStart, 30));
        hunt.AddHiddenPoint(hunt.LocationChallenges[1].Id, Guid.NewGuid(), NorthOf(TunnelsStart, 80));
        hunt.Publish();
        return hunt;
    }

    private static Location NorthOf(Location location, double meters)
    {
        return new Location(location.Latitude + meters / MetersPerDegreeOfLatitude, location.Longitude);
    }

    [Fact]
    public void Failed_submission_changes_neither_the_attempt_nor_its_deadline()
    {
        var hunt = CreatePublishedHunt();
        var attempt = hunt.Start(Guid.NewGuid(), QuizLocation, StartedAt);

        var result = HuntQuizSolver.Submit(hunt, attempt, [1], 10, StartedAt.AddHours(3));

        result.IsSolved.Should().BeFalse();
        attempt.Status.Should().Be(AttemptStatus.Started);
        attempt.SolvedChallengeCount.Should().Be(0);
        attempt.AreaRadius.Should().BeNull();
        attempt.ExpiresAt.Should().Be(StartedAt.AddHours(24));
    }

    [Fact]
    public void Solving_the_quiz_activates_the_first_location_challenge_with_an_area_reaching_its_farthest_hidden_point_and_a_deadline_24_hours_after_the_submission()
    {
        var hunt = CreatePublishedHunt();
        var attempt = hunt.Start(Guid.NewGuid(), QuizLocation, StartedAt);
        var submittedAt = StartedAt.AddHours(3);

        var result = HuntQuizSolver.Submit(hunt, attempt, [0], 10, submittedAt);

        result.IsSolved.Should().BeTrue();
        attempt.SolvedChallengeCount.Should().Be(1);
        attempt.AreaRadius.Should().BeApproximately(80 + 10, 0.001);
        attempt.ExpiresAt.Should().Be(submittedAt.AddHours(24));
    }
}
