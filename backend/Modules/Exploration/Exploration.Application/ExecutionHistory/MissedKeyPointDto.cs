using Exploration.Application.Tours;

namespace Exploration.Application.ExecutionHistory;

public sealed record MissedKeyPointDto(Guid KeyPointId, string Name, LocationDto Location);
