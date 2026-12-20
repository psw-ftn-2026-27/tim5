using FluentAssertions;
using Games.Domain.Quizzes;
using Games.Domain.TreasureHuntAttempts;
using Games.Domain.TreasureHunts;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.TreasureHuntAttempts;

public class TreasureHuntStarterTests
{
    private static readonly Location QuizLocation = new(45.2517, 19.8628);
    private static readonly DateTime Now = new(2026, 12, 9, 12, 0, 0, DateTimeKind.Utc);

    private static TreasureHunt CreatePublishedHunt()
    {
        var hunt = new TreasureHunt("Blago tvrđave", "Pronađite skriveno blago tvrđave.", 150);
        hunt.AddQuiz("Tajne tvrđave", "Odgovorite na pitanja.", QuizLocation,
            [new Question("Koliko hodnika ima tvrđava?", [new Answer("Oko 16 km", true), new Answer("Oko 2 km", false)])]);
        hunt.AddLocationChallenge("Kapije tvrđave", QuizLocation);
        hunt.AddLocationChallenge("Podzemni hodnici", QuizLocation);
        hunt.AddHiddenPoint(hunt.LocationChallenges[0].Id, Guid.NewGuid(), new Location(45.2522, 19.8615));
        hunt.AddHiddenPoint(hunt.LocationChallenges[1].Id, Guid.NewGuid(), new Location(45.2509, 19.8641));
        hunt.Publish();
        return hunt;
    }

    [Fact]
    public void User_without_access_to_the_hunt_cannot_start_it()
    {
        var hunt = CreatePublishedHunt();

        var starting = () => TreasureHuntStarter.Start(hunt, [], false, Guid.NewGuid(), QuizLocation, Now);

        starting.Should().Throw<DomainException>();
    }

    [Fact]
    public void User_with_a_started_attempt_cannot_start_another()
    {
        var hunt = CreatePublishedHunt();
        var userId = Guid.NewGuid();
        var startedAttempt = hunt.Start(userId, QuizLocation, Now.AddHours(-1));

        var starting = () => TreasureHuntStarter.Start(hunt, [startedAttempt], true, userId, QuizLocation, Now);

        starting.Should().Throw<DomainException>();
    }

    [Fact]
    public void User_whose_attempt_was_interrupted_starts_a_new_one()
    {
        var hunt = CreatePublishedHunt();
        var userId = Guid.NewGuid();
        var interruptedAttempt = hunt.Start(userId, QuizLocation, Now.AddDays(-2));
        interruptedAttempt.Abandon();

        var attempt = TreasureHuntStarter.Start(hunt, [interruptedAttempt], true, userId, QuizLocation, Now);

        attempt.Id.Should().NotBe(interruptedAttempt.Id);
        attempt.StartedAt.Should().Be(Now);
        attempt.Status.Should().Be(AttemptStatus.Started);
    }
}
