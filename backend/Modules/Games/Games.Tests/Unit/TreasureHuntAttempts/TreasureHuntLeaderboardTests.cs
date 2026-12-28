using FluentAssertions;
using Games.Domain.Quizzes;
using Games.Domain.TreasureHuntAttempts;
using Games.Domain.TreasureHunts;
using Xunit;

namespace Games.Tests.Unit.TreasureHuntAttempts;

public class TreasureHuntLeaderboardTests
{
    private static readonly Location QuizLocation = new(45.2517, 19.8628);
    private static readonly DateTime StartedAt = new(2026, 12, 9, 12, 0, 0, DateTimeKind.Utc);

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

    private static TreasureHuntAttempt CompleteAttempt(TreasureHunt hunt, int durationInMinutes)
    {
        var attempt = hunt.Start(Guid.NewGuid(), QuizLocation, StartedAt);
        attempt.SolveQuiz(120, StartedAt.AddMinutes(1));
        attempt.DiscoverPoint(hunt.LocationChallenges[0].HiddenPoints[0].Id, 1, 80, StartedAt.AddMinutes(2));
        attempt.DiscoverPoint(hunt.LocationChallenges[1].HiddenPoints[0].Id, 1, null, StartedAt.AddMinutes(durationInMinutes));
        return attempt;
    }

    [Fact]
    public void New_completion_in_first_place_pushes_off_only_the_attempt_that_was_third()
    {
        var hunt = CreatePublishedHunt();
        var first = CompleteAttempt(hunt, 30);
        var second = CompleteAttempt(hunt, 60);
        var third = CompleteAttempt(hunt, 90);
        var fourth = CompleteAttempt(hunt, 120);
        var newlyCompleted = CompleteAttempt(hunt, 15);

        var pushedOff = TreasureHuntLeaderboard.FindPushedOffPodium([fourth, second, third, first], newlyCompleted);

        pushedOff.Should().BeSameAs(third);
    }

    [Fact]
    public void New_completion_in_fourth_place_pushes_off_no_one()
    {
        var hunt = CreatePublishedHunt();
        var first = CompleteAttempt(hunt, 30);
        var second = CompleteAttempt(hunt, 60);
        var third = CompleteAttempt(hunt, 90);
        var newlyCompleted = CompleteAttempt(hunt, 120);

        var pushedOff = TreasureHuntLeaderboard.FindPushedOffPodium([first, second, third], newlyCompleted);

        pushedOff.Should().BeNull();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void With_fewer_than_three_completions_before_it_a_new_completion_in_first_place_pushes_off_no_one(int completionCount)
    {
        var hunt = CreatePublishedHunt();
        var completedAttempts = Enumerable.Range(1, completionCount)
            .Select(place => CompleteAttempt(hunt, place * 30))
            .ToList();
        var newlyCompleted = CompleteAttempt(hunt, 15);

        var pushedOff = TreasureHuntLeaderboard.FindPushedOffPodium(completedAttempts, newlyCompleted);

        pushedOff.Should().BeNull();
    }
}
