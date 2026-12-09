using FluentAssertions;
using Games.Domain.Quizzes;
using Games.Domain.SocialChallenges;
using Games.Domain.TreasureHuntAttempts;
using Games.Domain.TreasureHunts;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.TreasureHunts;

public class TreasureHuntTests
{
    private static readonly DateTime Now = new(2026, 12, 9, 12, 0, 0, DateTimeKind.Utc);

    private static Location CreateLocation() => new(45.2517, 19.8628);

    private static List<Question> CreateQuestions() =>
        [new Question("Koliko hodnika ima tvrđava?", [new Answer("Oko 16 km", true), new Answer("Oko 2 km", false)])];

    private static TreasureHunt CreateHunt() => new("Blago tvrđave", "Pronađite skriveno blago tvrđave.", 150);

    private static TreasureHunt CreateHuntWithQuiz()
    {
        var hunt = CreateHunt();
        hunt.AddQuiz("Tajne tvrđave", "Odgovorite na pitanja.", CreateLocation(), CreateQuestions());
        return hunt;
    }

    // The correct answers are at positions 0, 1, 0, 1.
    private static TreasureHunt CreateHuntWithFourQuestionQuiz()
    {
        var hunt = CreateHunt();
        hunt.AddQuiz("Tajne tvrđave", "Odgovorite na pitanja.", CreateLocation(),
            [
                new Question("Koliko hodnika ima tvrđava?", [new Answer("Oko 16 km", true), new Answer("Oko 2 km", false)]),
                new Question("Na kojoj reci je tvrđava?", [new Answer("Sava", false), new Answer("Dunav", true)]),
                new Question("Kako se zove sat na tvrđavi?", [new Answer("Pijani sat", true), new Answer("Kameni sat", false)]),
                new Question("Ko je gradio tvrđavu?", [new Answer("Turci", false), new Answer("Austrijanci", true)])
            ]);
        return hunt;
    }

    private static TreasureHunt CreateHuntWithThreeChallenges()
    {
        var hunt = CreateHunt();
        hunt.AddLocationChallenge("Kapije tvrđave", CreateLocation());
        hunt.AddLocationChallenge("Podzemni hodnici", CreateLocation());
        hunt.AddLocationChallenge("Bastion", CreateLocation());
        return hunt;
    }

    private static List<string> NamesByOrderNumber(TreasureHunt hunt) =>
        hunt.LocationChallenges.OrderBy(challenge => challenge.OrderNumber).Select(challenge => challenge.Name).ToList();

    private static TreasureHunt CreateHuntWithOneHiddenPoint()
    {
        var hunt = CreateHunt();
        hunt.AddLocationChallenge("Kapije tvrđave", CreateLocation());
        hunt.AddHiddenPoint(hunt.LocationChallenges[0].Id, Guid.NewGuid(), new Location(45.2522, 19.8615));
        return hunt;
    }

    private static TreasureHunt CreatePublishableHunt()
    {
        var hunt = CreateHuntWithQuiz();
        hunt.AddLocationChallenge("Kapije tvrđave", CreateLocation());
        hunt.AddLocationChallenge("Podzemni hodnici", CreateLocation());
        hunt.AddHiddenPoint(hunt.LocationChallenges[0].Id, Guid.NewGuid(), new Location(45.2522, 19.8615));
        hunt.AddHiddenPoint(hunt.LocationChallenges[1].Id, Guid.NewGuid(), new Location(45.2509, 19.8641));
        return hunt;
    }

    private static TreasureHunt CreateHuntIn(ChallengeStatus status)
    {
        var hunt = CreatePublishableHunt();
        switch (status)
        {
            case ChallengeStatus.Published:
                hunt.Publish();
                break;
            case ChallengeStatus.Retired:
                hunt.Publish();
                hunt.Retire();
                break;
            case ChallengeStatus.Archived:
                hunt.Archive();
                break;
        }
        return hunt;
    }

    [Theory]
    [InlineData("", "Pronađite blago.", 150)]
    [InlineData("   ", "Pronađite blago.", 150)]
    [InlineData("Blago tvrđave", "", 150)]
    [InlineData("Blago tvrđave", "   ", 150)]
    [InlineData("Blago tvrđave", "Pronađite blago.", 0)]
    [InlineData("Blago tvrđave", "Pronađite blago.", -10)]
    public void Hunt_without_a_name_or_description_or_with_xp_not_greater_than_zero_cannot_be_created(string name, string description, int xp)
    {
        var creation = () => new TreasureHunt(name, description, xp);

        creation.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData("   ", "Novi opis.", 100)]
    [InlineData("Novo ime", "   ", 100)]
    [InlineData("Novo ime", "Novi opis.", 0)]
    public void Changing_a_hunt_cannot_write_an_invalid_name_description_or_xp_into_it(string name, string description, int xp)
    {
        var hunt = CreateHunt();

        var update = () => hunt.Update(name, description, xp);

        update.Should().Throw<DomainException>();
        hunt.Name.Should().Be("Blago tvrđave");
        hunt.Description.Should().Be("Pronađite skriveno blago tvrđave.");
        hunt.Xp.Should().Be(150);
    }

    [Fact]
    public void Hunt_does_not_take_a_second_quiz()
    {
        var hunt = CreateHuntWithQuiz();

        var adding = () => hunt.AddQuiz("Drugi kviz", "Nova uputstva.", CreateLocation(), CreateQuestions());

        adding.Should().Throw<DomainException>();
        hunt.Quiz!.Name.Should().Be("Tajne tvrđave");
    }

    [Theory]
    [InlineData("", "Odgovorite na pitanja.")]
    [InlineData("   ", "Odgovorite na pitanja.")]
    [InlineData("Tajne tvrđave", "")]
    [InlineData("Tajne tvrđave", "   ")]
    public void Quiz_without_a_name_or_instructions_is_not_added(string name, string instructions)
    {
        var hunt = CreateHunt();

        var adding = () => hunt.AddQuiz(name, instructions, CreateLocation(), CreateQuestions());

        adding.Should().Throw<DomainException>();
        hunt.Quiz.Should().BeNull();
    }

    [Fact]
    public void Quiz_without_questions_is_not_added()
    {
        var hunt = CreateHunt();

        var adding = () => hunt.AddQuiz("Tajne tvrđave", "Odgovorite na pitanja.", CreateLocation(), []);

        adding.Should().Throw<DomainException>();
        hunt.Quiz.Should().BeNull();
    }

    [Fact]
    public void Changing_the_quiz_of_a_hunt_without_one_is_rejected()
    {
        var hunt = CreateHunt();

        var change = () => hunt.ChangeQuiz("Tajne tvrđave", "Odgovorite na pitanja.", CreateLocation(), CreateQuestions());

        change.Should().Throw<NotFoundException>();
        hunt.Quiz.Should().BeNull();
    }

    [Fact]
    public void Removing_the_quiz_of_a_hunt_without_one_is_rejected()
    {
        var hunt = CreateHunt();

        var removal = () => hunt.RemoveQuiz();

        removal.Should().Throw<NotFoundException>();
    }

    [Fact]
    public void New_location_challenge_gets_the_next_order_number()
    {
        var hunt = CreateHuntWithThreeChallenges();

        hunt.AddLocationChallenge("Petrovaradinski sat", CreateLocation());

        hunt.LocationChallenges.Single(challenge => challenge.Name == "Petrovaradinski sat")
            .OrderNumber.Should().Be(4);
    }

    [Fact]
    public void Challenges_after_a_removed_location_challenge_get_an_order_number_smaller_by_one()
    {
        var hunt = CreateHuntWithThreeChallenges();
        var removed = hunt.LocationChallenges.Single(challenge => challenge.Name == "Podzemni hodnici");

        hunt.RemoveLocationChallenge(removed.Id);

        hunt.LocationChallenges.Single(challenge => challenge.Name == "Kapije tvrđave").OrderNumber.Should().Be(1);
        hunt.LocationChallenges.Single(challenge => challenge.Name == "Bastion").OrderNumber.Should().Be(2);
    }

    [Theory]
    [InlineData("Kapije tvrđave", 3, new[] { "Podzemni hodnici", "Bastion", "Kapije tvrđave" })]
    [InlineData("Bastion", 1, new[] { "Bastion", "Kapije tvrđave", "Podzemni hodnici" })]
    public void Moving_a_location_challenge_forward_or_backward_shifts_the_others_and_keeps_the_numbers_from_one_to_n(
        string name, int orderNumber, string[] expectedNames)
    {
        var hunt = CreateHuntWithThreeChallenges();
        var challenge = hunt.LocationChallenges.Single(challenge => challenge.Name == name);

        hunt.MoveLocationChallenge(challenge.Id, orderNumber);

        NamesByOrderNumber(hunt).Should().Equal(expectedNames);
        hunt.LocationChallenges.Select(challenge => challenge.OrderNumber).Should().BeEquivalentTo([1, 2, 3]);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(4)]
    public void Moving_a_location_challenge_to_an_order_number_outside_one_to_n_is_rejected(int orderNumber)
    {
        var hunt = CreateHuntWithThreeChallenges();
        var challenge = hunt.LocationChallenges.Single(challenge => challenge.Name == "Podzemni hodnici");

        var move = () => hunt.MoveLocationChallenge(challenge.Id, orderNumber);

        move.Should().Throw<DomainException>();
        NamesByOrderNumber(hunt).Should().Equal("Kapije tvrđave", "Podzemni hodnici", "Bastion");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Location_challenge_without_a_name_is_not_added(string name)
    {
        var hunt = CreateHunt();

        var adding = () => hunt.AddLocationChallenge(name, CreateLocation());

        adding.Should().Throw<DomainException>();
        hunt.LocationChallenges.Should().BeEmpty();
    }

    [Fact]
    public void Location_challenge_without_a_start_location_is_not_added()
    {
        var hunt = CreateHunt();

        var adding = () => hunt.AddLocationChallenge("Kapije tvrđave", null!);

        adding.Should().Throw<DomainException>();
        hunt.LocationChallenges.Should().BeEmpty();
    }

    [Fact]
    public void Changing_a_location_challenge_that_is_not_in_the_hunt_is_rejected()
    {
        var hunt = CreateHuntWithThreeChallenges();

        var change = () => hunt.ChangeLocationChallenge(Guid.NewGuid(), "Petrovaradinski sat", CreateLocation());

        change.Should().Throw<NotFoundException>();
        hunt.LocationChallenges.Should().NotContain(challenge => challenge.Name == "Petrovaradinski sat");
    }

    [Fact]
    public void Removing_a_location_challenge_that_is_not_in_the_hunt_is_rejected()
    {
        var hunt = CreateHuntWithThreeChallenges();

        var removal = () => hunt.RemoveLocationChallenge(Guid.NewGuid());

        removal.Should().Throw<NotFoundException>();
        hunt.LocationChallenges.Should().HaveCount(3);
    }

    [Fact]
    public void Hidden_point_is_not_added_to_a_location_challenge_that_is_not_in_the_hunt()
    {
        var hunt = CreateHuntWithThreeChallenges();

        var adding = () => hunt.AddHiddenPoint(Guid.NewGuid(), Guid.NewGuid(), new Location(45.2522, 19.8615));

        adding.Should().Throw<NotFoundException>();
        hunt.LocationChallenges.Should().OnlyContain(challenge => challenge.HiddenPoints.Count == 0);
    }

    [Fact]
    public void Hidden_point_is_not_added_without_a_photo()
    {
        var hunt = CreateHuntWithThreeChallenges();
        var challenge = hunt.LocationChallenges[0];

        var adding = () => hunt.AddHiddenPoint(challenge.Id, Guid.Empty, new Location(45.2522, 19.8615));

        adding.Should().Throw<DomainException>();
        challenge.HiddenPoints.Should().BeEmpty();
    }

    [Fact]
    public void Hidden_point_is_not_added_without_a_location()
    {
        var hunt = CreateHuntWithThreeChallenges();
        var challenge = hunt.LocationChallenges[0];

        var adding = () => hunt.AddHiddenPoint(challenge.Id, Guid.NewGuid(), null!);

        adding.Should().Throw<DomainException>();
        challenge.HiddenPoints.Should().BeEmpty();
    }

    [Fact]
    public void Changing_a_hidden_point_that_is_not_in_the_location_challenge_is_rejected()
    {
        var hunt = CreateHuntWithOneHiddenPoint();
        var challenge = hunt.LocationChallenges[0];
        var imageId = challenge.HiddenPoints[0].ImageId;

        var change = () => hunt.ChangeHiddenPoint(challenge.Id, Guid.NewGuid(), Guid.NewGuid(), new Location(45.2509, 19.8641));

        change.Should().Throw<NotFoundException>();
        challenge.HiddenPoints.Should().ContainSingle()
            .Which.ImageId.Should().Be(imageId);
    }

    [Fact]
    public void Removing_a_hidden_point_that_is_not_in_the_location_challenge_is_rejected()
    {
        var hunt = CreateHuntWithOneHiddenPoint();
        var challenge = hunt.LocationChallenges[0];

        var removal = () => hunt.RemoveHiddenPoint(challenge.Id, Guid.NewGuid());

        removal.Should().Throw<NotFoundException>();
        challenge.HiddenPoints.Should().HaveCount(1);
    }

    [Fact]
    public void Draft_hunt_with_a_quiz_and_two_location_challenges_with_hidden_points_becomes_published()
    {
        var hunt = CreatePublishableHunt();

        hunt.Publish();

        hunt.Status.Should().Be(ChallengeStatus.Published);
    }

    [Fact]
    public void Hunt_without_a_quiz_is_not_published()
    {
        var hunt = CreatePublishableHunt();
        hunt.RemoveQuiz();

        var publishing = () => hunt.Publish();

        publishing.Should().Throw<DomainException>();
        hunt.Status.Should().Be(ChallengeStatus.Draft);
    }

    [Fact]
    public void Hunt_with_fewer_than_two_location_challenges_is_not_published()
    {
        var hunt = CreatePublishableHunt();
        hunt.RemoveLocationChallenge(hunt.LocationChallenges[1].Id);

        var publishing = () => hunt.Publish();

        publishing.Should().Throw<DomainException>();
        hunt.Status.Should().Be(ChallengeStatus.Draft);
    }

    [Fact]
    public void Hunt_with_a_location_challenge_without_a_hidden_point_is_not_published()
    {
        var hunt = CreatePublishableHunt();
        hunt.AddLocationChallenge("Bastion", CreateLocation());

        var publishing = () => hunt.Publish();

        publishing.Should().Throw<DomainException>();
        hunt.Status.Should().Be(ChallengeStatus.Draft);
    }

    [Theory]
    [InlineData(ChallengeStatus.Published)]
    [InlineData(ChallengeStatus.Retired)]
    [InlineData(ChallengeStatus.Archived)]
    public void Hunt_that_is_not_a_draft_is_not_published(ChallengeStatus status)
    {
        var hunt = CreateHuntIn(status);

        var publishing = () => hunt.Publish();

        publishing.Should().Throw<DomainException>();
        hunt.Status.Should().Be(status);
    }

    [Fact]
    public void Published_hunt_becomes_retired()
    {
        var hunt = CreateHuntIn(ChallengeStatus.Published);

        hunt.Retire();

        hunt.Status.Should().Be(ChallengeStatus.Retired);
    }

    [Theory]
    [InlineData(ChallengeStatus.Draft)]
    [InlineData(ChallengeStatus.Retired)]
    [InlineData(ChallengeStatus.Archived)]
    public void Hunt_that_is_not_published_is_not_retired(ChallengeStatus status)
    {
        var hunt = CreateHuntIn(status);

        var retiring = () => hunt.Retire();

        retiring.Should().Throw<DomainException>();
        hunt.Status.Should().Be(status);
    }

    [Theory]
    [InlineData(ChallengeStatus.Draft)]
    [InlineData(ChallengeStatus.Retired)]
    public void Draft_or_retired_hunt_becomes_archived(ChallengeStatus status)
    {
        var hunt = CreateHuntIn(status);

        hunt.Archive();

        hunt.Status.Should().Be(ChallengeStatus.Archived);
    }

    [Theory]
    [InlineData(ChallengeStatus.Published)]
    [InlineData(ChallengeStatus.Archived)]
    public void Published_or_archived_hunt_is_not_archived(ChallengeStatus status)
    {
        var hunt = CreateHuntIn(status);

        var archiving = () => hunt.Archive();

        archiving.Should().Throw<DomainException>();
        hunt.Status.Should().Be(status);
    }

    [Fact]
    public void Draft_hunt_can_be_deleted()
    {
        var hunt = CreateHuntIn(ChallengeStatus.Draft);

        var deletion = () => hunt.Delete();

        deletion.Should().NotThrow();
    }

    [Theory]
    [InlineData(ChallengeStatus.Published)]
    [InlineData(ChallengeStatus.Retired)]
    [InlineData(ChallengeStatus.Archived)]
    public void Hunt_that_is_not_a_draft_cannot_be_deleted(ChallengeStatus status)
    {
        var hunt = CreateHuntIn(status);

        var deletion = () => hunt.Delete();

        deletion.Should().Throw<DomainException>();
        hunt.Status.Should().Be(status);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(50)]
    public void Published_hunt_is_started_from_up_to_50_meters_of_its_quiz_and_the_attempt_records_the_start(double meters)
    {
        var hunt = CreateHuntIn(ChallengeStatus.Published);
        var userId = Guid.NewGuid();

        var attempt = hunt.Start(userId, NorthOfQuiz(meters), Now);

        attempt.UserId.Should().Be(userId);
        attempt.HuntId.Should().Be(hunt.Id);
        attempt.StartedAt.Should().Be(Now);
        attempt.Status.Should().Be(AttemptStatus.Started);
    }

    [Fact]
    public void Hunt_is_not_started_from_51_meters_of_its_quiz()
    {
        var hunt = CreateHuntIn(ChallengeStatus.Published);

        var starting = () => hunt.Start(Guid.NewGuid(), NorthOfQuiz(51), Now);

        starting.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(ChallengeStatus.Draft)]
    [InlineData(ChallengeStatus.Retired)]
    [InlineData(ChallengeStatus.Archived)]
    public void Hunt_that_is_not_published_is_not_started(ChallengeStatus status)
    {
        var hunt = CreateHuntIn(status);

        var starting = () => hunt.Start(Guid.NewGuid(), CreateLocation(), Now);

        starting.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(new[] { 0, 1, 1, 0 }, 2, true)]
    [InlineData(new[] { 0, 0, 1, 0 }, 1, false)]
    public void Quiz_is_solved_with_exactly_half_of_the_answers_correct_and_not_with_one_correct_answer_less(
        int[] selectedAnswers, int correctCount, bool isSolved)
    {
        var hunt = CreateHuntWithFourQuestionQuiz();

        var result = hunt.GradeQuiz(selectedAnswers);

        result.CorrectCount.Should().Be(correctCount);
        result.QuestionCount.Should().Be(4);
        result.IsSolved.Should().Be(isSolved);
    }

    [Fact]
    public void Submission_missing_an_answer_to_a_question_is_rejected()
    {
        var hunt = CreateHuntWithFourQuestionQuiz();

        var grading = () => hunt.GradeQuiz([0, 1, 0]);

        grading.Should().Throw<DomainException>();
    }

    // One degree of latitude is about 111 195 m, a little more than the haversine formula gives,
    // so the location lands a fraction of a millimetre short of the requested distance.
    private static Location NorthOfQuiz(double meters)
    {
        var quizLocation = CreateLocation();
        return new Location(quizLocation.Latitude + meters / 111_195, quizLocation.Longitude);
    }
}
