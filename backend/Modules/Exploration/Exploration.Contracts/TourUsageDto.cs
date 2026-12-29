namespace Exploration.Contracts;

// One tourist who started a tour: whether any of their executions of it was completed, and the
// rating of their review of it, if they wrote one.
public sealed record TourUsageDto(Guid TourId, Guid TouristId, bool Completed, int? Rating);
