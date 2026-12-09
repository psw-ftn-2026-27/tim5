using FluentAssertions;
using Games.Domain.Quizzes;
using Games.Domain.SocialChallenges;
using Games.Domain.TreasureHuntAttempts;
using Games.Domain.TreasureHunts;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.TreasureHunts;

public class TreasureHuntArchiverTests
{
    private static readonly Location QuizLocation = new(45.2517, 19.8628);
    private static readonly DateTime StartedAt = new(2026, 12, 9, 12, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime ArchivedAt = new(2026, 12, 20, 12, 0, 0, DateTimeKind.Utc);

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

    private static TreasureHuntAttempt CompleteAttempt(TreasureHunt hunt, DateTime startedAt, int durationInMinutes)
    {
        var attempt = hunt.Start(Guid.NewGuid(), QuizLocation, startedAt);
        attempt.SolveQuiz(120, startedAt.AddMinutes(1));
        attempt.DiscoverPoint(hunt.LocationChallenges[0].HiddenPoints[0].Id, 1, 80, startedAt.AddMinutes(2));
        attempt.DiscoverPoint(hunt.LocationChallenges[1].HiddenPoints[0].Id, 1, null, startedAt.AddMinutes(durationInMinutes));
        return attempt;
    }

    [Fact]
    public void Retired_hunt_with_a_started_attempt_is_not_archived()
    {
        var hunt = CreatePublishedHunt();
        var startedAttempt = hunt.Start(Guid.NewGuid(), QuizLocation, StartedAt);
        hunt.Retire();

        var archiving = () => TreasureHuntArchiver.Archive(hunt, [startedAttempt], ArchivedAt);

        archiving.Should().Throw<DomainException>();
        hunt.Status.Should().Be(ChallengeStatus.Retired);
    }

    [Fact]
    public void Three_shortest_durations_get_the_badges_for_places_one_two_and_three_and_the_fourth_gets_none()
    {
        var hunt = CreatePublishedHunt();
        var thirdFastest = CompleteAttempt(hunt, StartedAt, 90);
        var fastest = CompleteAttempt(hunt, StartedAt, 30);
        var slowest = CompleteAttempt(hunt, StartedAt, 120);
        var secondFastest = CompleteAttempt(hunt, StartedAt, 60);
        hunt.Retire();

        TreasureHuntArchiver.Archive(hunt, [thirdFastest, fastest, slowest, secondFastest], ArchivedAt);

        fastest.Badge.Should().Be(new Badge(1, ArchivedAt));
        secondFastest.Badge.Should().Be(new Badge(2, ArchivedAt));
        thirdFastest.Badge.Should().Be(new Badge(3, ArchivedAt));
        slowest.Badge.Should().BeNull();
    }

    [Fact]
    public void For_the_same_duration_the_earlier_completion_gets_the_better_place()
    {
        var hunt = CreatePublishedHunt();
        var laterCompletion = CompleteAttempt(hunt, StartedAt.AddHours(1), 60);
        var earlierCompletion = CompleteAttempt(hunt, StartedAt, 60);
        hunt.Retire();

        TreasureHuntArchiver.Archive(hunt, [laterCompletion, earlierCompletion], ArchivedAt);

        earlierCompletion.Badge!.Place.Should().Be(1);
        laterCompletion.Badge!.Place.Should().Be(2);
    }

    [Fact]
    public void With_two_completions_only_the_badges_for_places_one_and_two_are_awarded()
    {
        var hunt = CreatePublishedHunt();
        var slower = CompleteAttempt(hunt, StartedAt, 90);
        var faster = CompleteAttempt(hunt, StartedAt, 45);
        hunt.Retire();

        TreasureHuntArchiver.Archive(hunt, [slower, faster], ArchivedAt);

        faster.Badge!.Place.Should().Be(1);
        slower.Badge!.Place.Should().Be(2);
        hunt.Status.Should().Be(ChallengeStatus.Archived);
    }

    [Fact]
    public void Interrupted_attempt_is_not_ranked_and_gets_no_badge()
    {
        var hunt = CreatePublishedHunt();
        var interrupted = hunt.Start(Guid.NewGuid(), QuizLocation, StartedAt);
        interrupted.Abandon();
        var completed = CompleteAttempt(hunt, StartedAt, 60);
        hunt.Retire();

        TreasureHuntArchiver.Archive(hunt, [interrupted, completed], ArchivedAt);

        interrupted.Badge.Should().BeNull();
        completed.Badge!.Place.Should().Be(1);
    }
}
