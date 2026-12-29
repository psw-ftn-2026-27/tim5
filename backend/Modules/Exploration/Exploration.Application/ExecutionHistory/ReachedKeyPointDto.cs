using Exploration.Application.Tours;

namespace Exploration.Application.ExecutionHistory;

public sealed record ReachedKeyPointDto(Guid KeyPointId, string Name, LocationDto Location, DateTime ReachedAt);
