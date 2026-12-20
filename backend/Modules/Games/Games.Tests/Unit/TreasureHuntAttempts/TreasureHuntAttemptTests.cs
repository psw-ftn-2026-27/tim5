using FluentAssertions;
using Games.Domain.Quizzes;
using Games.Domain.TreasureHuntAttempts;
using Games.Domain.TreasureHunts;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.TreasureHuntAttempts;

public class TreasureHuntAttemptTests
{
    private static readonly Location QuizLocation = new(45.2517, 19.8628);
    private static readonly DateTime StartedAt = new(2026, 12, 9, 12, 0, 0, DateTimeKind.Utc);

    private static TreasureHuntAttempt CreateStartedAttempt()
    {
        var hunt = new TreasureHunt("Blago tvrđave", "Pronađite skriveno blago tvrđave.", 150);
        hunt.AddQuiz("Tajne tvrđave", "Odgovorite na pitanja.", QuizLocation,
            [new Question("Koliko hodnika ima tvrđava?", [new Answer("Oko 16 km", true), new Answer("Oko 2 km", false)])]);
        hunt.AddLocationChallenge("Kapije tvrđave", QuizLocation);
        hunt.AddLocationChallenge("Podzemni hodnici", QuizLocation);
        hunt.AddHiddenPoint(hunt.LocationChallenges[0].Id, Guid.NewGuid(), new Location(45.2522, 19.8615));
        hunt.AddHiddenPoint(hunt.LocationChallenges[1].Id, Guid.NewGuid(), new Location(45.2509, 19.8641));
        hunt.Publish();
        return hunt.Start(Guid.NewGuid(), QuizLocation, StartedAt);
    }

    [Fact]
    public void Started_attempt_whose_deadline_has_passed_is_interrupted_when_it_expires()
    {
        var attempt = CreateStartedAttempt();

        attempt.Expire(StartedAt.AddHours(24).AddMinutes(1));

        attempt.Status.Should().Be(AttemptStatus.Interrupted);
    }

    [Fact]
    public void Started_attempt_whose_deadline_has_not_passed_stays_started_when_its_expiry_runs()
    {
        var attempt = CreateStartedAttempt();

        attempt.Expire(StartedAt.AddHours(23).AddMinutes(59));

        attempt.Status.Should().Be(AttemptStatus.Started);
    }

    [Fact]
    public void Started_attempt_becomes_interrupted_when_it_is_abandoned()
    {
        var attempt = CreateStartedAttempt();

        attempt.Abandon();

        attempt.Status.Should().Be(AttemptStatus.Interrupted);
    }

    [Fact]
    public void Interrupted_attempt_cannot_be_abandoned()
    {
        var attempt = CreateStartedAttempt();
        attempt.Abandon();

        var abandoning = () => attempt.Abandon();

        abandoning.Should().Throw<DomainException>();
        attempt.Status.Should().Be(AttemptStatus.Interrupted);
    }

    [Fact]
    public void Quiz_is_not_solved_in_an_interrupted_attempt()
    {
        var attempt = CreateStartedAttempt();
        attempt.Abandon();

        var solving = () => attempt.SolveQuiz(120, StartedAt.AddHours(1));

        solving.Should().Throw<DomainException>();
        attempt.SolvedChallengeCount.Should().Be(0);
        attempt.ExpiresAt.Should().Be(StartedAt.AddHours(24));
    }

    [Fact]
    public void Quiz_is_not_solved_again_once_it_is_solved()
    {
        var attempt = CreateStartedAttempt();
        attempt.SolveQuiz(120, StartedAt.AddHours(1));

        var solving = () => attempt.SolveQuiz(80, StartedAt.AddHours(2));

        solving.Should().Throw<DomainException>();
        attempt.SolvedChallengeCount.Should().Be(1);
        attempt.AreaRadius.Should().Be(120);
        attempt.ExpiresAt.Should().Be(StartedAt.AddHours(25));
    }

    [Fact]
    public void Point_is_not_discovered_in_an_interrupted_attempt()
    {
        var attempt = CreateStartedAttempt();
        attempt.SolveQuiz(120, StartedAt.AddHours(1));
        attempt.Abandon();

        var discovering = () => attempt.DiscoverPoint(Guid.NewGuid(), 1, 80, StartedAt.AddHours(2));

        discovering.Should().Throw<DomainException>();
        attempt.DiscoveredPointIds.Should().BeEmpty();
        attempt.SolvedChallengeCount.Should().Be(1);
    }

    [Fact]
    public void Point_is_not_discovered_once_the_deadline_of_the_active_challenge_has_passed()
    {
        var attempt = CreateStartedAttempt();
        attempt.SolveQuiz(120, StartedAt.AddHours(1));

        var discovering = () => attempt.DiscoverPoint(Guid.NewGuid(), 1, 80, StartedAt.AddHours(25).AddMinutes(1));

        discovering.Should().Throw<DomainException>();
        attempt.DiscoveredPointIds.Should().BeEmpty();
        attempt.SolvedChallengeCount.Should().Be(1);
        attempt.Status.Should().Be(AttemptStatus.Started);
    }
}
