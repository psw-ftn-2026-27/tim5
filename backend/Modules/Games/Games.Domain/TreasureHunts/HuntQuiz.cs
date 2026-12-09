using Games.Domain.Quizzes;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.TreasureHunts;

public sealed class HuntQuiz : Entity
{
    private readonly List<Question> _questions = [];

    public string Name { get; private set; }
    public string Instructions { get; private set; }
    public Location Location { get; private set; }
    public IReadOnlyList<Question> Questions => _questions;

    private HuntQuiz()
    {
        Name = null!;
        Instructions = null!;
        Location = null!;
    }

    // Created only through TreasureHunt, which guards when its challenges may change.
    internal HuntQuiz(string name, string instructions, Location location, List<Question> questions)
        : base(Guid.NewGuid())
    {
        Name = null!;
        Instructions = null!;
        Location = null!;
        Change(name, instructions, location, questions);
    }

    internal void Change(string name, string instructions, Location location, List<Question> questions)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("A quiz requires a name.");
        }
        if (string.IsNullOrWhiteSpace(instructions))
        {
            throw new DomainException("A quiz requires instructions.");
        }
        if (location is null)
        {
            throw new DomainException("A quiz requires a location.");
        }
        if (questions is null || questions.Count == 0)
        {
            throw new DomainException("A quiz requires at least one question.");
        }

        Name = name;
        Instructions = instructions;
        Location = location;
        _questions.Clear();
        _questions.AddRange(questions);
    }
}
