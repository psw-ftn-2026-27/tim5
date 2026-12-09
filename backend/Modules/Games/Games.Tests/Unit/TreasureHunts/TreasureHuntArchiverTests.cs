using FluentAssertions;
using Games.Domain.Quizzes;
using Games.Domain.SocialChallenges;
using Games.Domain.TreasureHunts;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.TreasureHunts;

public class TreasureHuntArchiverTests
{
    private static readonly Location QuizLocation = new(45.2517, 19.8628);

    [Fact]
    public void Retired_hunt_with_a_started_attempt_is_not_archived()
    {
        var hunt = new TreasureHunt("Blago tvrđave", "Pronađite skriveno blago tvrđave.", 150);
        hunt.AddQuiz("Tajne tvrđave", "Odgovorite na pitanja.", QuizLocation,
            [new Question("Koliko hodnika ima tvrđava?", [new Answer("Oko 16 km", true), new Answer("Oko 2 km", false)])]);
        hunt.AddLocationChallenge("Kapije tvrđave", QuizLocation);
        hunt.AddLocationChallenge("Podzemni hodnici", QuizLocation);
        hunt.AddHiddenPoint(hunt.LocationChallenges[0].Id, Guid.NewGuid(), new Location(45.2522, 19.8615));
        hunt.AddHiddenPoint(hunt.LocationChallenges[1].Id, Guid.NewGuid(), new Location(45.2509, 19.8641));
        hunt.Publish();
        var startedAttempt = hunt.Start(Guid.NewGuid(), QuizLocation, new DateTime(2026, 12, 9, 12, 0, 0, DateTimeKind.Utc));
        hunt.Retire();

        var archiving = () => TreasureHuntArchiver.Archive(hunt, [startedAttempt]);

        archiving.Should().Throw<DomainException>();
        hunt.Status.Should().Be(ChallengeStatus.Retired);
    }
}
