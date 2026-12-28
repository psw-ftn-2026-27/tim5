namespace Games.Domain.TreasureHuntAttempts;

// Not stored: what an attempt or a race team's run needs to record the hidden point a position discovers.
// PointCount is the number of the active challenge's points; NextAreaRadius is empty when that challenge is the last.
internal sealed record PointDiscovery(Guid PointId, int PointCount, double? NextAreaRadius);
