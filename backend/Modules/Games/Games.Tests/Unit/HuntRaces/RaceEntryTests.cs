using FluentAssertions;
using Games.Domain.HuntRaces;
using Games.Domain.Quizzes;
using Games.Domain.TreasureHuntAttempts;
using Games.Domain.TreasureHunts;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.HuntRaces;

public class RaceEntryTests
{
    private static readonly Location QuizLocation = new(45.2517, 19.8628);
    private static readonly DateTime Now = new(2026, 12, 9, 12, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Tomorrow = Now.AddDays(1);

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

    private static TreasureHuntAttempt CreateCompletedAttempt(TreasureHunt hunt, Guid userId)
    {
        var attempt = hunt.Start(userId, QuizLocation, Now.AddDays(-2));
        attempt.SolveQuiz(20, Now.AddDays(-2));
        attempt.DiscoverPoint(hunt.LocationChallenges[0].HiddenPoints[0].Id, 1, 20, Now.AddDays(-2));
        attempt.DiscoverPoint(hunt.LocationChallenges[1].HiddenPoints[0].Id, 1, null, Now.AddDays(-2));
        return attempt;
    }

    private static HuntRace CreateRaceWithATeam(TreasureHunt hunt)
    {
        var race = RaceScheduler.Schedule(hunt, [], "Trka tvrđave", new RaceSchedule(Tomorrow, 120), 6, Now);
        race.RegisterTeam(Guid.NewGuid(), "Lavovi", Now);
        return race;
    }

    [Fact]
    public void Player_who_reached_the_treasure_of_the_hunt_cannot_register_a_team()
    {
        var hunt = CreatePublishedHunt();
        var userId = Guid.NewGuid();
        var completedAttempt = CreateCompletedAttempt(hunt, userId);
        var race = CreateRaceWithATeam(hunt);

        var registering = () => RaceEntry.Register(race, [completedAttempt], userId, "Orlovi", Now);

        registering.Should().Throw<DomainException>();
    }

    [Fact]
    public void Player_who_reached_the_treasure_of_the_hunt_cannot_join_a_team()
    {
        var hunt = CreatePublishedHunt();
        var userId = Guid.NewGuid();
        var completedAttempt = CreateCompletedAttempt(hunt, userId);
        var race = CreateRaceWithATeam(hunt);

        var joining = () => RaceEntry.Join(race, [completedAttempt], userId, race.Teams[0].Code, Now);

        joining.Should().Throw<DomainException>();
    }

    [Fact]
    public void Started_solo_attempt_of_the_hunt_is_interrupted_when_the_player_registers_a_team()
    {
        var hunt = CreatePublishedHunt();
        var userId = Guid.NewGuid();
        var startedAttempt = hunt.Start(userId, QuizLocation, Now.AddHours(-1));
        var race = CreateRaceWithATeam(hunt);

        RaceEntry.Register(race, [startedAttempt], userId, "Orlovi", Now);

        startedAttempt.Status.Should().Be(AttemptStatus.Interrupted);
    }

    [Fact]
    public void Started_solo_attempt_of_the_hunt_is_interrupted_when_the_player_joins_a_team()
    {
        var hunt = CreatePublishedHunt();
        var userId = Guid.NewGuid();
        var startedAttempt = hunt.Start(userId, QuizLocation, Now.AddHours(-1));
        var race = CreateRaceWithATeam(hunt);

        RaceEntry.Join(race, [startedAttempt], userId, race.Teams[0].Code, Now);

        startedAttempt.Status.Should().Be(AttemptStatus.Interrupted);
    }
}
