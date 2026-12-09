using Games.Domain.Quizzes;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.TreasureHunts;

public sealed class HuntLocationChallenge : Entity
{
    private readonly List<HuntHiddenPoint> _hiddenPoints = [];

    public string Name { get; private set; }
    public int OrderNumber { get; private set; }
    public Location StartLocation { get; private set; }
    public IReadOnlyList<HuntHiddenPoint> HiddenPoints => _hiddenPoints;

    private HuntLocationChallenge()
    {
        Name = null!;
        StartLocation = null!;
    }

    // Created only through TreasureHunt, which guards when its challenges may change
    // and assigns the order numbers.
    internal HuntLocationChallenge(string name, int orderNumber, Location startLocation)
        : base(Guid.NewGuid())
    {
        Name = null!;
        StartLocation = null!;
        Change(name, startLocation);
        OrderNumber = orderNumber;
    }

    internal void Change(string name, Location startLocation)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("A location challenge requires a name.");
        }
        if (startLocation is null)
        {
            throw new DomainException("A location challenge requires a start location.");
        }

        Name = name;
        StartLocation = startLocation;
    }

    internal void ChangeOrderNumber(int orderNumber)
    {
        OrderNumber = orderNumber;
    }

    internal void AddHiddenPoint(Guid imageId, Location location)
    {
        _hiddenPoints.Add(new HuntHiddenPoint(imageId, location));
    }

    internal void ChangeHiddenPoint(Guid pointId, Guid imageId, Location location)
    {
        GetHiddenPoint(pointId).Change(imageId, location);
    }

    internal void RemoveHiddenPoint(Guid pointId)
    {
        _hiddenPoints.Remove(GetHiddenPoint(pointId));
    }

    private HuntHiddenPoint GetHiddenPoint(Guid pointId)
    {
        var point = _hiddenPoints.FirstOrDefault(point => point.Id == pointId);
        if (point is null)
        {
            throw new NotFoundException($"Hidden point {pointId} does not exist.");
        }
        return point;
    }
}
