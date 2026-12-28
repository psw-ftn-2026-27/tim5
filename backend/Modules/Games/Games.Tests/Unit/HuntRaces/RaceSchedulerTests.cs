using FluentAssertions;
using Games.Domain.HuntRaces;
using Games.Domain.Quizzes;
using Games.Domain.TreasureHunts;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.HuntRaces;

public class RaceSchedulerTests
{
    private static readonly DateTime Now = new(2026, 12, 9, 12, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Tomorrow = Now.AddDays(1);

    private static TreasureHunt CreateCompleteHunt()
    {
        var location = new Location(45.2517, 19.8628);
        var hunt = new TreasureHunt("Blago tvrđave", "Pronađite skriveno blago tvrđave.", 150);
        hunt.AddQuiz("Tajne tvrđave", "Odgovorite na pitanja.", location,
            [new Question("Koliko hodnika ima tvrđava?", [new Answer("Oko 16 km", true), new Answer("Oko 2 km", false)])]);
        hunt.AddLocationChallenge("Kapije tvrđave", location);
        hunt.AddLocationChallenge("Podzemni hodnici", location);
        hunt.AddHiddenPoint(hunt.LocationChallenges[0].Id, Guid.NewGuid(), new Location(45.2522, 19.8615));
        hunt.AddHiddenPoint(hunt.LocationChallenges[1].Id, Guid.NewGuid(), new Location(45.2509, 19.8641));
        return hunt;
    }

    private static TreasureHunt CreatePublishedHunt()
    {
        var hunt = CreateCompleteHunt();
        hunt.Publish();
        return hunt;
    }

    // From 10:00 to 12:00 tomorrow.
    private static HuntRace ScheduleMorningRace(TreasureHunt hunt)
    {
        return RaceScheduler.Schedule(hunt, [], "Jutarnja trka", new RaceSchedule(Tomorrow.Date.AddHours(10), 120), 6, Now);
    }

    [Fact]
    public void Race_on_a_hunt_that_is_not_published_is_rejected()
    {
        var hunt = CreateCompleteHunt();

        var scheduling = () => RaceScheduler.Schedule(hunt, [], "Trka tvrđave", new RaceSchedule(Tomorrow, 120), 6, Now);

        scheduling.Should().Throw<DomainException>();
    }

    [Fact]
    public void Race_overlapping_another_race_of_the_hunt_is_rejected()
    {
        var hunt = CreatePublishedHunt();
        var morningRace = ScheduleMorningRace(hunt);

        var scheduling = () => RaceScheduler.Schedule(
            hunt, [morningRace], "Podnevna trka", new RaceSchedule(Tomorrow.Date.AddHours(11), 120), 6, Now);

        scheduling.Should().Throw<DomainException>();
    }

    [Fact]
    public void Race_starting_exactly_when_another_race_of_the_hunt_ends_is_scheduled()
    {
        var hunt = CreatePublishedHunt();
        var morningRace = ScheduleMorningRace(hunt);

        var race = RaceScheduler.Schedule(
            hunt, [morningRace], "Podnevna trka", new RaceSchedule(Tomorrow.Date.AddHours(12), 120), 6, Now);

        race.Status.Should().Be(RaceStatus.Scheduled);
        race.HuntId.Should().Be(hunt.Id);
    }

    [Fact]
    public void Race_in_the_time_of_a_cancelled_race_of_the_hunt_is_scheduled()
    {
        var hunt = CreatePublishedHunt();
        var cancelledRace = ScheduleMorningRace(hunt);
        cancelledRace.Cancel();

        var race = RaceScheduler.Schedule(
            hunt, [cancelledRace], "Nova jutarnja trka", new RaceSchedule(Tomorrow.Date.AddHours(10), 120), 6, Now);

        race.Status.Should().Be(RaceStatus.Scheduled);
    }
}
