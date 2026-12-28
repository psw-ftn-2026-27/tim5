using Games.Domain.Quizzes;
using Games.Domain.SocialChallenges;
using Games.Domain.TreasureHuntAttempts;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.TreasureHunts;

public sealed class TreasureHunt : AggregateRoot
{
    // Also the distance from which a race team's member may submit the quiz's answers.
    public const int StartDistanceInMeters = 50;

    private readonly List<HuntLocationChallenge> _locationChallenges = [];

    public string Name { get; private set; }
    public string Description { get; private set; }
    public int Xp { get; private set; }
    public ChallengeStatus Status { get; private set; }
    // The quiz has no order number: it is always solved first.
    public HuntQuiz? Quiz { get; private set; }
    public IReadOnlyList<HuntLocationChallenge> LocationChallenges => _locationChallenges;

    private TreasureHunt()
    {
        Name = null!;
        Description = null!;
    }

    public TreasureHunt(string name, string description, int xp)
        : base(Guid.NewGuid())
    {
        Validate(name, description, xp);

        Name = name;
        Description = description;
        Xp = xp;
        Status = ChallengeStatus.Draft;
    }

    public void Update(string name, string description, int xp)
    {
        if (!CanModify())
        {
            throw new DomainException("Only a draft treasure hunt can be changed.");
        }
        Validate(name, description, xp);

        Name = name;
        Description = description;
        Xp = xp;
    }

    public void AddQuiz(string name, string instructions, Location location, List<Question> questions)
    {
        if (!CanModify())
        {
            throw new DomainException("The challenges of a treasure hunt can be changed only while it is a draft.");
        }
        if (Quiz is not null)
        {
            throw new DomainException("A treasure hunt can have only one quiz.");
        }

        Quiz = new HuntQuiz(name, instructions, location, questions);
    }

    public void ChangeQuiz(string name, string instructions, Location location, List<Question> questions)
    {
        if (!CanModify())
        {
            throw new DomainException("The challenges of a treasure hunt can be changed only while it is a draft.");
        }

        GetQuiz().Change(name, instructions, location, questions);
    }

    public void RemoveQuiz()
    {
        if (!CanModify())
        {
            throw new DomainException("The challenges of a treasure hunt can be changed only while it is a draft.");
        }

        if (Quiz is null)
        {
            throw new NotFoundException("The treasure hunt has no quiz.");
        }

        Quiz = null;
    }

    // The new challenge gets the next order number, so the numbers stay 1 to n.
    public void AddLocationChallenge(string name, Location startLocation)
    {
        if (!CanModify())
        {
            throw new DomainException("The challenges of a treasure hunt can be changed only while it is a draft.");
        }

        _locationChallenges.Add(new HuntLocationChallenge(name, _locationChallenges.Count + 1, startLocation));
    }

    public void ChangeLocationChallenge(Guid challengeId, string name, Location startLocation)
    {
        if (!CanModify())
        {
            throw new DomainException("The challenges of a treasure hunt can be changed only while it is a draft.");
        }

        GetLocationChallenge(challengeId).Change(name, startLocation);
    }

    // Places the challenge at the given order number; the challenges in between shift by one.
    public void MoveLocationChallenge(Guid challengeId, int orderNumber)
    {
        if (!CanModify())
        {
            throw new DomainException("The challenges of a treasure hunt can be changed only while it is a draft.");
        }
        var challenge = GetLocationChallenge(challengeId);
        if (orderNumber < 1 || orderNumber > _locationChallenges.Count)
        {
            throw new DomainException($"A location challenge can be moved only to an order number from 1 to {_locationChallenges.Count}.");
        }

        var ordered = _locationChallenges.OrderBy(other => other.OrderNumber).ToList();
        ordered.Remove(challenge);
        ordered.Insert(orderNumber - 1, challenge);
        for (var i = 0; i < ordered.Count; i++)
        {
            ordered[i].ChangeOrderNumber(i + 1);
        }
    }

    // The challenges after the removed one move one place forward, so the numbers stay 1 to n.
    public void RemoveLocationChallenge(Guid challengeId)
    {
        if (!CanModify())
        {
            throw new DomainException("The challenges of a treasure hunt can be changed only while it is a draft.");
        }
        var challenge = GetLocationChallenge(challengeId);

        _locationChallenges.Remove(challenge);
        foreach (var other in _locationChallenges.Where(other => other.OrderNumber > challenge.OrderNumber))
        {
            other.ChangeOrderNumber(other.OrderNumber - 1);
        }
    }

    public void AddHiddenPoint(Guid challengeId, Guid imageId, Location location)
    {
        if (!CanModify())
        {
            throw new DomainException("Hidden points can be changed only while the treasure hunt is a draft.");
        }

        GetLocationChallenge(challengeId).AddHiddenPoint(imageId, location);
    }

    public void ChangeHiddenPoint(Guid challengeId, Guid pointId, Guid imageId, Location location)
    {
        if (!CanModify())
        {
            throw new DomainException("Hidden points can be changed only while the treasure hunt is a draft.");
        }

        GetLocationChallenge(challengeId).ChangeHiddenPoint(pointId, imageId, location);
    }

    public void RemoveHiddenPoint(Guid challengeId, Guid pointId)
    {
        if (!CanModify())
        {
            throw new DomainException("Hidden points can be changed only while the treasure hunt is a draft.");
        }

        GetLocationChallenge(challengeId).RemoveHiddenPoint(pointId);
    }

    // The quiz itself already guarantees its location and at least one question.
    public void Publish()
    {
        if (Status != ChallengeStatus.Draft)
        {
            throw new DomainException("Only a draft treasure hunt can be published.");
        }
        if (Quiz is null)
        {
            throw new DomainException("A treasure hunt requires a quiz before it is published.");
        }
        if (_locationChallenges.Count < 2)
        {
            throw new DomainException("A treasure hunt requires at least two location challenges before it is published.");
        }
        if (_locationChallenges.Any(challenge => challenge.HiddenPoints.Count == 0))
        {
            throw new DomainException("Every location challenge of a treasure hunt requires a hidden point before it is published.");
        }

        Status = ChallengeStatus.Published;
    }

    // Attempts already started may still be finished.
    public void Retire()
    {
        if (Status != ChallengeStatus.Published)
        {
            throw new DomainException("Only a published treasure hunt can be retired.");
        }

        Status = ChallengeStatus.Retired;
    }

    public void Archive()
    {
        if (Status != ChallengeStatus.Draft && Status != ChallengeStatus.Retired)
        {
            throw new DomainException("Only a draft or retired treasure hunt can be archived.");
        }

        Status = ChallengeStatus.Archived;
    }

    // Does not change the hunt: each user's attempt is a separate aggregate. A published hunt
    // always has a quiz, and the quiz's location is where the hunt starts.
    public TreasureHuntAttempt Start(Guid userId, Location userPosition, DateTime now)
    {
        if (Status != ChallengeStatus.Published)
        {
            throw new DomainException("Only a published treasure hunt can be started.");
        }
        if (userPosition.DistanceTo(Quiz!.Location) > StartDistanceInMeters)
        {
            throw new DomainException($"Come within {StartDistanceInMeters} m of the quiz to start the treasure hunt.");
        }

        return new TreasureHuntAttempt(userId, Id, now);
    }

    // Only the quiz sees which answers are correct.
    public QuizResult GradeQuiz(IReadOnlyList<int> selectedAnswers)
    {
        return GetQuiz().Grade(selectedAnswers);
    }

    // The circle a user searches in: from the challenge's start location to its farthest hidden point, plus
    // extraMeters, so the circle does not give the points away. A published hunt's every challenge has a hidden point.
    public double AreaRadiusOf(int orderNumber, double extraMeters)
    {
        var challenge = _locationChallenges.FirstOrDefault(challenge => challenge.OrderNumber == orderNumber);
        if (challenge is null)
        {
            throw new NotFoundException($"The treasure hunt has no location challenge with order number {orderNumber}.");
        }

        var farthestPointDistance = challenge.HiddenPoints.Max(point => challenge.StartLocation.DistanceTo(point.Location));
        return farthestPointDistance + extraMeters;
    }

    // Its challenges are deleted together with it. A hunt that was ever published is
    // never deleted, because Payment and the leaderboard still refer to it.
    public void Delete()
    {
        if (Status != ChallengeStatus.Draft)
        {
            throw new DomainException("Only a draft treasure hunt can be deleted.");
        }
    }

    private bool CanModify()
    {
        return Status == ChallengeStatus.Draft;
    }

    private HuntQuiz GetQuiz()
    {
        if (Quiz is null)
        {
            throw new NotFoundException("The treasure hunt has no quiz.");
        }
        return Quiz;
    }

    private HuntLocationChallenge GetLocationChallenge(Guid challengeId)
    {
        var challenge = _locationChallenges.FirstOrDefault(challenge => challenge.Id == challengeId);
        if (challenge is null)
        {
            throw new NotFoundException($"Location challenge {challengeId} does not exist in the treasure hunt.");
        }
        return challenge;
    }

    private static void Validate(string name, string description, int xp)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("A treasure hunt requires a name.");
        }
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new DomainException("A treasure hunt requires a description.");
        }
        if (xp <= 0)
        {
            throw new DomainException("A treasure hunt requires an XP reward greater than zero.");
        }
    }
}
